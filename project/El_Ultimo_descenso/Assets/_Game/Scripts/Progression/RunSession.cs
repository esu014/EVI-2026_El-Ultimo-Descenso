using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ElUltimoDescenso
{
    public enum RunMode { Playing, Paused, Upgrades, Blessing, Defeat, ConfirmReturn, StorageError, Narrative, Reunion, Victory, Introduction, Memory, Journal, FeedbackSettings, MainMenu, ConfirmNewGame, ConfirmMainMenu, ConfirmQuit, Controls, Onboarding, Splash, Credits, PlayMenu, Map }

    public sealed class RunSession : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] RoomController[] rooms;
        // Tests redirect persistence before loading the scene; normal play uses persistentDataPath.
        internal static string ProgressPathOverride;
        internal static int? BlessingSeedOverride;
        internal static int? LayoutSeedOverride;
        internal static Action QuitOverride;
        public RunPlan Plan { get; private set; }
        System.Random blessingRandom = new System.Random();
        public GameFeedback Feedback { get; private set; }
        Health health;
        MeleeAttack attack;
        Camera worldCamera;
        BlessingAltar pendingBlessing;
        NarrativeShrine pendingNarrative;
        MemoryFragment pendingMemory;
        public StoryFragmentId PendingStoryFragment => pendingMemory != null ? pendingMemory.Id : StoryFragmentId.None;
        public bool HasRenounced { get; private set; }
        RunMode confirmationOrigin, optionsOrigin = RunMode.Paused, controlsOrigin = RunMode.Paused, quitOrigin;
        bool quitInvoked;
        internal const float SplashDuration = 3f;
        float splashElapsed;
        RunMode splashDestination;
        public bool CanContinue => Progress != null && Progress.HasSavedProgress;
        public bool IsFrontEnd => Mode == RunMode.Splash || Mode == RunMode.MainMenu || Mode == RunMode.PlayMenu || Mode == RunMode.Credits || Mode == RunMode.ConfirmNewGame || Mode == RunMode.ConfirmQuit ||
            Mode == RunMode.StorageError || Mode == RunMode.Introduction || Mode == RunMode.Onboarding ||
            (Mode == RunMode.FeedbackSettings && optionsOrigin != RunMode.Paused) ||
            (Mode == RunMode.Controls && (controlsOrigin == RunMode.MainMenu || (controlsOrigin == RunMode.FeedbackSettings && optionsOrigin != RunMode.Paused)));
        public string ControlsBackLabel => controlsOrigin == RunMode.FeedbackSettings ? "Volver a opciones · Esc" : controlsOrigin == RunMode.MainMenu ? "Volver al menú principal · Esc" : "Volver a la pausa · Esc";
        public string OptionsBackLabel => optionsOrigin == RunMode.MainMenu ? "Volver al menú principal · Esc" : optionsOrigin == RunMode.StorageError ? "Volver · Esc" : "Volver a la pausa · Esc";
        public string SavedSummary => Progress == null ? "" : $"{Progress.Memories} recuerdos · Salud {Progress.VitalityLevel}/5 · Hacha {Progress.DamageLevel}/5 · Historia {Progress.StoryFragmentCount}/3";
        public PlayerController Player => player;
        public IReadOnlyList<RoomController> Rooms => rooms;
        public RoomController CurrentRoom => rooms[CurrentRoomIndex];
        public int CurrentRoomIndex { get; private set; }
        public RunMode Mode { get; private set; }
        public ProgressService Progress { get; private set; }
        readonly HashSet<BlessingKind> blessings = new HashSet<BlessingKind>();
        public bool HasFilo => blessings.Contains(BlessingKind.Filo);
        public bool HasEscarcha => blessings.Contains(BlessingKind.Escarcha);
        public bool HasVigor => blessings.Contains(BlessingKind.Vigor);
        public bool HasEco => blessings.Contains(BlessingKind.Eco);
        public IReadOnlyList<BlessingKind> OfferedBlessings => pendingBlessing != null ? pendingBlessing.Offers : Array.Empty<BlessingKind>();
        public bool HasPaso => blessings.Contains(BlessingKind.Paso);
        public bool HasBlessing(BlessingKind kind) => blessings.Contains(kind);
        public string BlessingSummary => blessings.Count == 0 ? "ninguna" :
            string.Join(" · ", new List<string>(BlessingNames()));
        IEnumerable<string> BlessingNames()
        {
            if (HasFilo) yield return "Filo";
            if (HasEscarcha) yield return "Escarcha";
            if (HasPaso) yield return "Paso";
            if (HasVigor) yield return "Vigor";
            if (HasEco) yield return "Eco";
        }
        void ClearBlessings()
        {
            blessings.Clear(); pendingBlessing = null;
            attack.SetBonusDamage(0); attack.AppliesFrost = false; attack.EchoEnabled = false;
            player.SetQuickStep(false); health.SetTemporaryMaximumBonus(0);
        }
        public string Message { get; private set; }

        void Start()
        {
            Feedback = GameFeedback.Ensure(gameObject);
            health = player.GetComponent<Health>(); attack = player.GetComponent<MeleeAttack>();
            worldCamera = Camera.main; health.Died += OnPlayerDied;
            foreach (var room in rooms) room.Completed += OnRoomCompleted;
            InitializeProgress();
            splashDestination = Mode; splashElapsed = 0;
            SetMode(RunMode.Splash);
        }
        public void InitializeProgress()
        {
            try
            {
                string path = ProgressPathOverride ?? Path.Combine(Application.persistentDataPath, "progress-v1.json");
                Progress = new ProgressService(new ProgressStore(path));
                ReturnToBase("Valhalla · Acércate al altar para mejorar o a la puerta para descender.");
                Message = ""; SetMode(RunMode.MainMenu);
            }
            catch (Exception error) when (IsStorageError(error))
            {
                Message = error.Message; SetMode(RunMode.StorageError);
            }
        }
        static bool IsStorageError(Exception error) => error is IOException || error is UnauthorizedAccessException;
        void Update()
        {
            if (worldCamera != null) worldCamera.orthographicSize = Mathf.Max(7.8f, 10.4f / worldCamera.aspect);
            var keyboard = Keyboard.current;
            if (Mode == RunMode.Splash)
            {
                splashElapsed += Time.unscaledDeltaTime;
                if (splashElapsed >= SplashDuration || (keyboard != null && keyboard.anyKey.wasPressedThisFrame)) SkipSplash();
                // The key dismissing the splash must not also act on the destination screen.
                return;
            }
            if (Mode == RunMode.Map)
            {
                if (keyboard != null && (keyboard.tabKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame))
                    CloseMap();
                return;
            }
            if (Mode == RunMode.Playing && Plan != null && keyboard != null && keyboard.tabKey.wasPressedThisFrame)
            {
                OpenMap();
                return;
            }
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                if (Mode == RunMode.Playing) SetMode(RunMode.Paused);
                else if (Mode == RunMode.FeedbackSettings) CloseFeedbackSettings();
                else if (Mode == RunMode.Controls) CloseControls();
                else if (Mode == RunMode.Credits) CloseCredits();
                else if (Mode == RunMode.PlayMenu) ClosePlayMenu();
                else if (Mode == RunMode.ConfirmNewGame) CancelNewGame();
                else if (Mode == RunMode.ConfirmMainMenu) CancelMainMenu();
                else if (Mode == RunMode.ConfirmQuit) CancelQuit();
                else if (Mode == RunMode.Journal) CloseJournal();
                else if (Mode == RunMode.ConfirmReturn) SetMode(confirmationOrigin);
                else if (Mode == RunMode.Paused || Mode == RunMode.Upgrades || Mode == RunMode.Blessing) Resume();
            }
            if (Mode == RunMode.Onboarding && keyboard != null && keyboard.eKey.wasPressedThisFrame) CompleteGuidance();
            else if (Mode == RunMode.Introduction && keyboard != null && keyboard.eKey.wasPressedThisFrame) CompleteIntroduction();
            else if (Mode == RunMode.Memory && keyboard != null && keyboard.eKey.wasPressedThisFrame) AcknowledgeMemory();
            else if (Mode == RunMode.Narrative && keyboard != null && keyboard.eKey.wasPressedThisFrame) AcknowledgeNarrative();
            else if (Mode == RunMode.Reunion && keyboard != null && keyboard.eKey.wasPressedThisFrame) ShowVictory();
            else if (Mode == RunMode.Defeat && keyboard != null && keyboard.eKey.wasPressedThisFrame) ReturnAfterDefeat();
            else if (Mode == RunMode.Playing)
            {
                if (keyboard != null && keyboard.eKey.wasPressedThisFrame) InteractNearest();
                if (Mode != RunMode.Playing) return;
                foreach (var door in CurrentRoom.Doors)
                    if (door.HasCrossed(player.transform.position)) { door.Interact(this); break; }
            }
        }
        internal void SkipSplash()
        {
            if (Mode == RunMode.Splash) SetMode(splashDestination);
        }
        public void OpenPlayMenu() { if (Mode == RunMode.MainMenu) SetMode(RunMode.PlayMenu); }
        public void ClosePlayMenu() { if (Mode == RunMode.PlayMenu) SetMode(RunMode.MainMenu); }
        public bool ContinueFromMenu()
        {
            if (Mode != RunMode.PlayMenu || !CanContinue) return false;
            try
            {
                string path = ProgressPathOverride ?? Path.Combine(Application.persistentDataPath, "progress-v1.json");
                Progress = new ProgressService(new ProgressStore(path)); PreparePlay(); return true;
            }
            catch (Exception error) when (IsStorageError(error))
            { Message = error.Message; SetMode(RunMode.StorageError); return false; }
        }
        public bool RequestNewGame()
        {
            if (Mode != RunMode.PlayMenu) return false;
            Message = "";
            if (CanContinue) { SetMode(RunMode.ConfirmNewGame); return true; }
            return StartFreshGame();
        }
        bool StartFreshGame()
        {
            try { Progress.Reset(); }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudo guardar la nueva partida. El progreso anterior se conserva. " + error.Message; return false; }
            PreparePlay(); return true;
        }
        public bool ConfirmNewGame() => Mode == RunMode.ConfirmNewGame && StartFreshGame();
        public void CancelNewGame() { if (Mode == RunMode.ConfirmNewGame) { Message = ""; SetMode(RunMode.PlayMenu); } }
        void PreparePlay()
        {
            ReturnToBase("Valhalla · E en el altar para mejorar. La puerta derecha inicia el descenso.");
            if (!Progress.IntroductionSeen) SetMode(RunMode.Introduction);
            else if (!Progress.GuidanceSeen) SetMode(RunMode.Onboarding);
        }
        public bool CompleteGuidance()
        {
            if (Mode != RunMode.Onboarding) return false;
            try { Progress.RecordGuidance(); }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudo guardar la guía. Puedes reintentar. " + error.Message; return false; }
            Message = "Valhalla · E en el altar para mejorar. La puerta derecha inicia el descenso. Esc permite consultar los controles.";
            SetMode(RunMode.Playing); return true;
        }
        public void RequestMainMenu()
        {
            if (Mode == RunMode.Paused && !CurrentRoom.IsBase) { SetMode(RunMode.ConfirmMainMenu); return; }
            if (Mode == RunMode.Paused || Mode == RunMode.Defeat || Mode == RunMode.Victory || Mode == RunMode.Introduction || Mode == RunMode.Onboarding) ReturnToMainMenu();
        }
        void ReturnToMainMenu() { ReturnToBase(""); SetMode(RunMode.MainMenu); }
        public void ConfirmMainMenu() { if (Mode == RunMode.ConfirmMainMenu) ReturnToMainMenu(); }
        public void CancelMainMenu() { if (Mode == RunMode.ConfirmMainMenu) SetMode(RunMode.Paused); }
        public void OpenCredits() { if (Mode == RunMode.MainMenu) SetMode(RunMode.Credits); }
        public void CloseCredits() { if (Mode == RunMode.Credits) SetMode(RunMode.MainMenu); }
        public void OpenControls()
        {
            if (Mode != RunMode.MainMenu && Mode != RunMode.Paused && Mode != RunMode.FeedbackSettings) return;
            controlsOrigin = Mode; SetMode(RunMode.Controls);
        }
        public void CloseControls() { if (Mode == RunMode.Controls) SetMode(controlsOrigin); }
        public void RequestQuit()
        {
            if (Mode != RunMode.MainMenu && Mode != RunMode.StorageError) return;
            quitOrigin = Mode; quitInvoked = false; SetMode(RunMode.ConfirmQuit);
        }
        public void CancelQuit() { if (Mode == RunMode.ConfirmQuit && !quitInvoked) SetMode(quitOrigin); }
        public bool ConfirmQuit()
        {
            if (Mode != RunMode.ConfirmQuit || quitInvoked) return false;
            quitInvoked = true; Feedback?.SaveSettings();
            if (QuitOverride != null) QuitOverride();
            else
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            return true;
        }
        public InteractionPoint NearestInteraction()
        {
            InteractionPoint nearest = null; float distance = InteractionPoint.Radius;
            foreach (var point in CurrentRoom.Interactions)
            {
                if (point == null || !point.isActiveAndEnabled || !point.IsAvailable) continue;
                float candidate = Vector2.Distance(player.transform.position, point.transform.position);
                if (candidate < distance) { nearest = point; distance = candidate; }
            }
            return nearest;
        }
        public bool InteractNearest() => Mode == RunMode.Playing && NearestInteraction() is InteractionPoint point && point.Interact(this);
        public bool UseDoor(RoomDoor door)
        {
            if (Mode != RunMode.Playing || door.Owner != CurrentRoom || !door.IsOpen ||
                Vector2.Distance(player.transform.position, door.transform.position) > InteractionPoint.Radius) return false;
            if (CurrentRoom.IsBase) { BeginDescent(); GameFeedback.Emit(FeedbackCue.Door, player.transform.position); return true; }
            if (door.Destination == 0)
            {
                if (door.CompletesDescent) ReturnToBase("Has regresado al Valhalla. Conservas tus recuerdos y mejoras.");
                else RequestReturn();
                return true;
            }
            RoomDoor entry = null;
            foreach (var candidate in rooms[door.Destination].Doors) if (candidate.Destination == CurrentRoomIndex) entry = candidate;
            ChangeRoom(door.Destination, entry);
            GameFeedback.Emit(FeedbackCue.Door, player.transform.position);
            return true;
        }
        void BeginDescent()
        {
            HasRenounced = false; ClearBlessings();
            blessingRandom = new System.Random(BlessingSeedOverride ?? UnityEngine.Random.Range(0, int.MaxValue));
            for (int i = 1; i < rooms.Length; i++) rooms[i].ResetForAttempt();
            Plan = GetComponent<RunGenerator>().Build(this, LayoutSeedOverride ?? UnityEngine.Random.Range(0, int.MaxValue));
            RoomDoor entry = null; foreach (var door in rooms[1].Doors) if (door.Destination == 0) entry = door;
            ChangeRoom(1, entry);
            Message = "Clic izquierdo · Atacar. Espacio · Esquivar. Derrota al guerrero y recoge el cristal azul. TAB abre el mapa.";
        }
        void ChangeRoom(int destination, RoomDoor entry)
        {
            Feedback?.ClearSceneEffects();
            CurrentRoom.gameObject.SetActive(false);
            InvalidateMap();
            CurrentRoomIndex = destination;
            CurrentRoom.gameObject.SetActive(true);
            player.ResetMotion(destination == 0 ? new Vector2(-5, 0) : entry != null ? (Vector2)entry.transform.position - entry.Outward * 2.45f : new Vector2(-6.8f, 0));
            Physics2D.SyncTransforms();
            CurrentRoom.Enter(health, this);
            if (CurrentRoom.IsCleared && CurrentRoom.Enemies.Count > 0 && destination != 9)
                Message = "Sala despejada · Pulsa TAB para localizar los encuentros pendientes.";
            else if (destination == 8) Message = CurrentRoom.NarrativeAcknowledged
                ? "El paso al Guardián está abierto." : "La puerta está sellada. Acércate a la inscripción y pulsa E.";
            else if (destination == 9 && CurrentRoom.IsCleared) Message = "Acércate al sello y pulsa E para decidir si renuncias al Valhalla.";
            else if (destination == 9) Message = "Guardián del Vínculo · Busca el hueco verde. A media vida embiste tras la oleada. Rompe el sello cuando caiga.";
            else if (destination == 2) Message = "Vigía · Su línea azul anuncia un disparo fijo. Muévete tras el aviso y acércate durante su recuperación.";
            else if (destination == 4 && !CurrentRoom.IsCleared) Message = "Custodio · Sal del círculo o esquiva la onda. Tras la embestida tienes un instante para atacar.";
            else if (destination == 5) Message = "Profundidades de Hel · El acorazado anuncia una embestida recta. Apártate y ataca mientras se recupera.";
            else if (destination == 12 || destination == 15) Message = "Refugio · Recoge la curación si la necesitas. Acércate a la marca azulada y pulsa E para leer su historia.";
            else if (destination == 6 || destination == 7 || destination == 13 || destination == 14) Message = "Los pinchos pasan de reposo a aviso ámbar y después a rojo. Rodéalos o cruza durante el reposo.";
            else if (destination > 0) Message = "Derrota a los enemigos para abrir las puertas. Las salas superadas conservan su estado.";
            SetMode(RunMode.Playing);
        }
        void ReturnToBase(string message)
        {
            HasRenounced = false; pendingNarrative = null; pendingMemory = null; ClearBlessings();
            for (int i = 1; i < rooms.Length; i++) rooms[i].ResetForAttempt();
            health.RestoreFull(Progress.MaximumHealth);
            attack.SetPermanentBonusDamage(Progress.DamageBonus);
            Plan = null;
            ChangeRoom(0, null); Message = message;
        }
        void OnPlayerDied() { if (HasRenounced) return; ClearBlessings(); Message = "Las bendiciones del intento se perderán. Conservas recuerdos y mejoras."; SetMode(RunMode.Defeat); }
        public int ClearedEncounters(int region)
        {
            int count = 0;
            foreach (int id in region == 1 ? RunPlan.UmbralCombats : RunPlan.DepthsCombats) if (rooms[id].IsCleared) count++;
            return count;
        }
        public string LocationLabel => CurrentRoom.DisplayName + (Plan == null || CurrentRoom.IsBase ? "" :
            $" · {ClearedEncounters(RunPlan.RegionOf(CurrentRoomIndex))}/5");
        DescentMap map;
        internal DescentMap Map => Plan == null ? null : map ?? (map = new DescentMap(this));
        internal void InvalidateMap() => map = null;
        public string RouteOverview => Map == null ? "El recorrido se genera al iniciar el descenso." :
            Map.Hint + "\n\n" + Map.Overview;
        RunMode mapOrigin;
        public void OpenMap()
        {
            if (Plan == null || (Mode != RunMode.Playing && Mode != RunMode.Paused)) return;
            mapOrigin = Mode;
            SetMode(RunMode.Map);
        }
        public void CloseMap()
        {
            if (Mode == RunMode.Map) SetMode(mapOrigin);
        }
        void OnRoomCompleted(RoomController room)
        {
            // Completed only fires on the last enemy death, never on a door crossing.
            int restored = 0;
            if (room == CurrentRoom && !room.IsBase && room.Enemies.Count > 0 && !health.IsDead)
            {
                bool defeatedBoss = false;
                foreach (var enemy in room.Enemies)
                    if (enemy != null && enemy.IsBoss) { defeatedBoss = true; break; }
                restored = health.Heal(defeatedBoss ? 40 : 20);
            }
            GameFeedback.Emit(FeedbackCue.RoomClear, room.RewardPosition);
            Feedback?.SetContext(Mode, CurrentRoom.LivingBoss != null);
            foreach (var candidate in rooms) candidate.RefreshDoors();
            Message = room.GetComponentInChildren<BindingSeal>(true) != null ?
                "El Guardián ha caído. Recoge los recuerdos y acércate al sello. E · Renunciar al Valhalla y reunirte con Sigrid." :
                $"Sala completada · {ClearedEncounters(RunPlan.RegionOf(CurrentRoomIndex))}/5 encuentros de la región. Consulta el mapa con TAB.";
            if (restored > 0) Message = $"+{restored} de salud · " + Message;
        }
        public bool CompleteIntroduction()
        {
            if (Mode != RunMode.Introduction) return false;
            try { Progress.RecordIntroduction(); }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudo guardar la introducción. Puedes reintentar. " + error.Message; return false; }
            Message = "Valhalla · Prepara el intento en el altar y cruza la puerta para descender.";
            SetMode(Progress.GuidanceSeen ? RunMode.Playing : RunMode.Onboarding); return true;
        }
        public bool OpenMemory(MemoryFragment fragment)
        {
            if (Mode != RunMode.Playing || fragment == null || fragment.Owner != CurrentRoom || fragment.Id == StoryFragmentId.None || fragment.Id != CurrentRoom.StoryFragment || !fragment.IsAvailable ||
                Vector2.Distance(player.transform.position, fragment.transform.position) > InteractionPoint.Radius) return false;
            pendingMemory = fragment; Message = ""; SetMode(RunMode.Memory); return true;
        }
        public bool AcknowledgeMemory()
        {
            if (Mode != RunMode.Memory || pendingMemory == null || pendingMemory.Owner != CurrentRoom) return false;
            bool newFragment = !Progress.HasStoryFragment(pendingMemory.Id);
            try { Progress.RecordStoryFragment(pendingMemory.Id); }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudo guardar el fragmento. Puedes reintentar. " + error.Message; return false; }
            pendingMemory = null; Message = $"Historia conservada · {Progress.StoryFragmentCount}/{StoryCatalog.All.Count} fragmentos en el diario de pausa.";
            SetMode(RunMode.Playing); GameFeedback.Emit(newFragment ? FeedbackCue.Story : FeedbackCue.Ui, player.transform.position); return true;
        }
        public void OpenFeedbackSettings()
        {
            if (Mode != RunMode.Paused && Mode != RunMode.MainMenu && Mode != RunMode.StorageError) return;
            optionsOrigin = Mode; SetMode(RunMode.FeedbackSettings);
        }
        public void CloseFeedbackSettings()
        {
            if (Mode != RunMode.FeedbackSettings) return;
            Feedback?.SaveSettings(); SetMode(optionsOrigin);
        }
        public void OpenJournal() { if (Mode == RunMode.Paused) SetMode(RunMode.Journal); }
        public void CloseJournal() { if (Mode == RunMode.Journal) SetMode(RunMode.Paused); }
        public string JournalText
        {
            get
            {
                var entries = new List<string> { "PRÓLOGO\n" + StoryCatalog.Introduction,
                    $"FRAGMENTOS DE HISTORIA · {Progress.StoryFragmentCount}/{StoryCatalog.All.Count}\nEstos descubrimientos no se gastan ni entregan moneda." };
                foreach (var id in StoryCatalog.All) entries.Add(Progress.HasStoryFragment(id) ? StoryCatalog.Title(id) + "\n" + StoryCatalog.Text(id) : "Fragmento sin descubrir");
                if (Progress.BindingDiscovered) entries.Add("LA INSCRIPCIÓN DEL VÍNCULO\n" + StoryCatalog.Binding);
                if (Progress.GameCompleted) entries.Add("EL REENCUENTRO\n" + StoryCatalog.Reunion);
                return string.Join("\n\n", entries);
            }
        }
        public bool OpenNarrative(NarrativeShrine shrine)
        {
            if (Mode != RunMode.Playing || shrine == null || shrine.Owner != CurrentRoom || !shrine.IsAvailable ||
                Vector2.Distance(player.transform.position, shrine.transform.position) > InteractionPoint.Radius) return false;
            pendingNarrative = shrine; SetMode(RunMode.Narrative); return true;
        }
        public bool AcknowledgeNarrative()
        {
            if (Mode != RunMode.Narrative || pendingNarrative == null || pendingNarrative.Owner != CurrentRoom) return false;
            try { Progress.RecordBindingDiscovery(); }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudo guardar el descubrimiento. Vuelve a intentarlo. " + error.Message; return false; }
            CurrentRoom.AcknowledgeNarrative(); pendingNarrative = null;
            Message = "El vínculo te devuelve al Valhalla cada vez que caes. Vence a su Guardián para poder romperlo.";
            SetMode(RunMode.Playing); return true;
        }
        public bool BreakSeal(BindingSeal seal)
        {
            if (Mode != RunMode.Playing || HasRenounced || seal == null || seal.Owner != CurrentRoom || !seal.IsAvailable ||
                !Progress.BindingDiscovered || health.IsDead ||
                Vector2.Distance(player.transform.position, seal.transform.position) > InteractionPoint.Radius) return false;
            try { Progress.RecordCompletion(); }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudo guardar el desenlace. El sello sigue disponible. " + error.Message; return false; }
            HasRenounced = true; ClearBlessings(); player.ResetMotion(player.transform.position);
            health.DodgeInvulnerable = true; seal.gameObject.SetActive(false);
            Message = "El vínculo se ha roto. Björn ya no regresará al Valhalla.";
            SetMode(RunMode.Reunion); GameFeedback.Emit(FeedbackCue.Ending, player.transform.position); return true;
        }
        public void ShowVictory() { if (Mode == RunMode.Reunion) SetMode(RunMode.Victory); }
        public void ReturnAfterVictory()
        {
            if (Mode == RunMode.Victory) ReturnToBase("Nuevo descenso · El desenlace y tus mejoras permanecen guardados.");
        }
        public void ReturnAfterDefeat()
        {
            if (Mode == RunMode.Defeat) ReturnToBase("Has regresado al Valhalla. Los recuerdos y las mejoras se conservan.");
        }
        public void RequestReturn()
        {
            if (CurrentRoom.IsBase || (Mode != RunMode.Playing && Mode != RunMode.Paused)) return;
            confirmationOrigin = Mode; SetMode(RunMode.ConfirmReturn);
        }
        public void ConfirmReturn()
        {
            if (Mode == RunMode.ConfirmReturn) ReturnToBase("Intento terminado · Conservas recuerdos y mejoras; las bendiciones se han perdido.");
        }
        public void CancelReturn() { if (Mode == RunMode.ConfirmReturn) SetMode(confirmationOrigin); }
        // Losing the window must never leave an unattended fight running.
        // Returning to it keeps the pause until the player explicitly resumes.
        void OnApplicationFocus(bool focused)
        {
            if (!focused && health != null) Pause();
        }
        void OnApplicationPause(bool paused)
        {
            if (paused && health != null) Pause();
        }
        public void Pause() { if (Mode == RunMode.Playing) SetMode(RunMode.Paused); }
        public void Resume()
        {
            if (Mode == RunMode.Paused || Mode == RunMode.Upgrades || Mode == RunMode.Blessing)
            { pendingBlessing = null; SetMode(RunMode.Playing); }
        }
        public bool CollectHealing(RoomController room)
        {
            if (Mode != RunMode.Playing || room != CurrentRoom || !room.IsCleared || room.IsBase ||
                room.HealingAmount <= 0 || room.HealingClaimed || room.HealingExpired || health.IsDead || health.Current >= health.Maximum ||
                Vector2.Distance(player.transform.position, room.HealingPosition) > .9f) return false;
            if (!room.ClaimHealing()) return false;
            int restored = health.Heal(room.HealingAmount);
            Message = $"+{restored} de salud · {health.Current}/{health.Maximum}";
            return true;
        }
        public bool CollectMemories(RoomController room)
        {
            if (Mode != RunMode.Playing || room != CurrentRoom || !room.IsCleared || room.IsBase || room.MemoryReward <= 0 || room.RewardClaimed || room.RewardExpired ||
                health.IsDead || Vector2.Distance(player.transform.position, room.RewardPosition) > .9f) return false;
            try
            {
                Progress.Credit(room.MemoryReward);
                room.ClaimMemories(); Message = $"+{room.MemoryReward} recuerdos · Progreso guardado";
                GameFeedback.Emit(FeedbackCue.Collect, player.transform.position);
                return true;
            }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudieron guardar los recuerdos. El objeto sigue disponible. " + error.Message; return false; }
        }
        public bool OpenUpgrades()
        {
            if (Mode != RunMode.Playing || !CurrentRoom.IsBase) return false;
            SetMode(RunMode.Upgrades); return true;
        }
        public bool BuyVitality()
        {
            if (Mode != RunMode.Upgrades || !CurrentRoom.IsBase) return false;
            try
            {
                if (!Progress.TryBuyVitality()) return false;
                health.RestoreFull(Progress.MaximumHealth);
                Message = $"Mejora guardada · Salud máxima: {health.Maximum}";
                SetMode(RunMode.Playing); GameFeedback.Emit(FeedbackCue.Purchase, player.transform.position); return true;
            }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudo guardar la compra; no se han gastado recuerdos. " + error.Message; return false; }
        }
        public bool BuyDamage()
        {
            if (Mode != RunMode.Upgrades || !CurrentRoom.IsBase) return false;
            try
            {
                if (!Progress.TryBuyDamage()) return false;
                attack.SetPermanentBonusDamage(Progress.DamageBonus);
                Message = $"Mejora guardada · Daño del hacha: {attack.Damage}";
                SetMode(RunMode.Playing); GameFeedback.Emit(FeedbackCue.Purchase, player.transform.position); return true;
            }
            catch (Exception error) when (IsStorageError(error))
            { Message = "No se pudo guardar la compra; no se han gastado recuerdos. " + error.Message; return false; }
        }
        public bool OpenBlessing(BlessingAltar altar)
        {
            if (Mode != RunMode.Playing || altar == null || altar.Owner != CurrentRoom || !altar.IsAvailable || blessings.Count >= BlessingCatalog.All.Count ||
                Vector2.Distance(player.transform.position, altar.transform.position) > InteractionPoint.Radius) return false;
            altar.PrepareOffers(blessings, blessingRandom);
            if (altar.Offers.Count == 0) return false;
            pendingBlessing = altar; SetMode(RunMode.Blessing); return true;
        }
        public bool ChooseFilo() => ChooseBlessing(BlessingKind.Filo);
        public bool ChooseBlessing(BlessingKind kind)
        {
            if (Mode != RunMode.Blessing || pendingBlessing == null || pendingBlessing.Owner != CurrentRoom ||
                !pendingBlessing.OffersBlessing(kind) ||
                HasBlessing(kind) || !pendingBlessing.Owner.ClaimBlessing()) return false;
            blessings.Add(kind); pendingBlessing = null;
            attack.SetBonusDamage(HasFilo ? 15 : 0); attack.AppliesFrost = HasEscarcha;
            attack.EchoEnabled = HasEco; player.SetQuickStep(HasPaso); health.SetTemporaryMaximumBonus(HasVigor ? 30 : 0);
            Message = BlessingCatalog.Name(kind) + " · " + BlessingCatalog.Description(kind);
            SetMode(RunMode.Playing); GameFeedback.Emit(FeedbackCue.Blessing, player.transform.position); return true;
        }
        void SetMode(RunMode mode)
        {
            Mode = mode; Time.timeScale = mode == RunMode.Playing ? 1 : 0;
            player.ControlsEnabled = mode == RunMode.Playing;
            player.SuppressAttackUntilRelease();
            Feedback?.SetContext(mode, CurrentRoom.LivingBoss != null);
        }
        void OnDestroy()
        {
            if (health != null) health.Died -= OnPlayerDied;
            foreach (var room in rooms) if (room != null) room.Completed -= OnRoomCompleted;
            if (player != null) player.ControlsEnabled = true;
            Time.timeScale = 1;
        }
    }
}
