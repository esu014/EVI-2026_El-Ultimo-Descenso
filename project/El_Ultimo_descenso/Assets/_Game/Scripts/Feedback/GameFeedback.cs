using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ElUltimoDescenso
{
    // Presentation only: this component never changes health, movement, combat clocks or Time.timeScale.
    public sealed partial class GameFeedback : MonoBehaviour
    {
        [Serializable] sealed class Settings
        {
            public int version = 1;
            public float music = .45f, effects = .7f;
            public bool impacts = true;
        }
        public struct Popup
        {
            public Vector2 Position;
            public string Text;
            public Color Color;
            public float Started;
        }
        sealed class Ring
        {
            public LineRenderer Line;
            public Vector2 Position;
            public Color Color;
            public float Started, Radius, Duration;
            public bool Active, Burst, Front;
            public float From, To, Width;
        }
        const int VoiceLimit = 12, VisualLimit = 16;
        static GameFeedback instance;
        internal static string SettingsPathOverride;
        readonly List<Popup> popups = new List<Popup>();
        readonly Dictionary<FeedbackCue, float> lastPlayed = new Dictionary<FeedbackCue, float>();
        readonly Dictionary<FeedbackCue, int> counts = new Dictionary<FeedbackCue, int>();
        readonly AudioSource[] voices = new AudioSource[VoiceLimit];
        readonly int[] priorities = new int[VoiceLimit];
        readonly float[] voiceStarted = new float[VoiceLimit];
        readonly Ring[] rings = new Ring[VisualLimit];
        AudioSource ambient, boss, ui;
        Settings settings = new Settings();
        FeedbackBank bank;
        string settingsPath;
        bool paused, bossContext, defeated, dirty;
        float saveAt;
        int nextRing;
        Camera listenerCamera;
        public static bool ImpactsEnabled => instance == null || instance.settings.impacts;
        public float MusicVolume => settings.music;
        public float EffectsVolume => settings.effects;
        public bool ShowImpacts => settings.impacts;
        public string SettingsError { get; private set; } = "";
        public IReadOnlyList<Popup> Popups => popups;
        internal FeedbackBank Bank => bank;
        internal bool BossContext => bossContext;
        internal bool WorldPaused => paused;
        internal int Count(FeedbackCue cue) => counts.TryGetValue(cue, out int value) ? value : 0;
        public static GameFeedback Ensure(GameObject host) => host.GetComponent<GameFeedback>() ?? host.AddComponent<GameFeedback>();
        void Awake()
        {
            instance = this; bank = Resources.Load<FeedbackBank>("FeedbackBank");
            settingsPath = SettingsPathOverride ?? Path.Combine(Application.persistentDataPath, "audio-settings-v1.json");
            try
            {
                if (File.Exists(settingsPath))
                {
                    var loaded = new Settings(); JsonUtility.FromJsonOverwrite(File.ReadAllText(settingsPath), loaded);
                    if (loaded.version != 1 || !ValidVolume(loaded.music) || !ValidVolume(loaded.effects)) throw new ArgumentException();
                    settings = loaded;
                }
            }
            catch (Exception error) when (StorageError(error) || error is ArgumentException)
            { SettingsError = "No se pudieron leer los ajustes de sonido. Se usan los valores iniciales."; }
            ambient = Source("Ambiente"); boss = Source("Guardianes"); ui = Source("Interfaz");
            ambient.loop = boss.loop = true; ambient.volume = boss.volume = 0;
            if (bank != null)
            {
                ambient.clip = bank.Ambient; boss.clip = bank.Boss;
                if (ambient.clip != null) ambient.Play(); if (boss.clip != null) boss.Play();
            }
            for (int i = 0; i < VoiceLimit; i++) voices[i] = Source("Efecto " + i);
            for (int i = 0; i < VisualLimit; i++)
            {
                var line = PrototypeVisuals.NewLine("Pulso de impacto", transform, Color.white, .035f);
                line.loop = true; line.enabled = false; rings[i] = new Ring { Line = line };
            }
        }
        static bool ValidVolume(float value) => !float.IsNaN(value) && !float.IsInfinity(value) && value >= 0 && value <= 1;
        static bool StorageError(Exception error) => error is IOException || error is UnauthorizedAccessException;
        AudioSource Source(string title)
        {
            var child = new GameObject(title); child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>(); source.playOnAwake = false;
            source.spatialBlend = 0; source.dopplerLevel = 0; return source;
        }
        public void ApplySettings(float music, float effects, bool impacts, bool save = true)
        {
            settings.music = ValidVolume(music) ? music : 0; settings.effects = ValidVolume(effects) ? effects : 0;
            settings.impacts = impacts;
            if (settings.music == 0) ambient.volume = boss.volume = 0;
            foreach (var source in voices) source.volume = settings.effects * .5f;
            ui.volume = settings.effects * .5f; UpdateEffectsLevels();
            if (!impacts) { ClearParticles(); popups.Clear(); foreach (var ring in rings) { ring.Active = false; ring.Line.enabled = false; } }
            if (save) { dirty = true; saveAt = Time.unscaledTime + .4f; }
        }
        public bool SaveSettings()
        {
            if (!dirty) return true;
            dirty = false;
            string temporary = settingsPath + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(settingsPath));
                File.WriteAllText(temporary, JsonUtility.ToJson(settings, true));
                if (File.Exists(settingsPath)) File.Replace(temporary, settingsPath, settingsPath + ".bak");
                else File.Move(temporary, settingsPath);
                SettingsError = ""; return true;
            }
            catch (Exception error) when (StorageError(error))
            { SettingsError = "No se pudieron guardar los ajustes. Se aplican durante esta sesión; puedes volver a cambiarlos para reintentar."; return false; }
            finally
            {
                try { if (File.Exists(temporary)) File.Delete(temporary); }
                catch (Exception error) when (StorageError(error)) { }
            }
        }
        public void SetContext(RunMode mode, bool hasBoss)
        {
            bossContext = hasBoss; defeated = mode == RunMode.Defeat || mode == RunMode.StorageError;
            bool nextPaused = mode != RunMode.Playing;
            if (paused == nextPaused) return;
            paused = nextPaused;
            foreach (var source in voices) { if (paused) source.Pause(); else source.UnPause(); }
            UpdateEffectsLevels();
        }
        public void ClearSceneEffects()
        {
            ClearParticles();
            popups.Clear(); foreach (var source in voices) source.Stop();
            foreach (var ring in rings) { ring.Active = false; ring.Line.enabled = false; }
        }
        static bool InterfaceCue(FeedbackCue cue) => cue == FeedbackCue.PlayerDeath || cue == FeedbackCue.Purchase ||
            cue == FeedbackCue.Story || cue == FeedbackCue.Ending || cue == FeedbackCue.Ui || cue == FeedbackCue.Blessing;
        static int Priority(FeedbackCue cue) => cue == FeedbackCue.PlayerDeath || cue == FeedbackCue.BossDeath ? 5 :
            cue == FeedbackCue.Shot || cue == FeedbackCue.Wave || cue == FeedbackCue.PlayerHurt || cue == FeedbackCue.WarningCharge || cue == FeedbackCue.WarningWave ? 4 :
            (int)cue >= (int)FeedbackCue.WarningMelee && (int)cue <= (int)FeedbackCue.WarningWave ? 3 :
            cue == FeedbackCue.Swing || cue == FeedbackCue.EnemySwing || cue == FeedbackCue.WallHit ? 1 : 2;
        public static bool Emit(FeedbackCue cue, Vector2 position) => instance != null && instance.Present(cue, position);
        bool Present(FeedbackCue cue, Vector2 position)
        {
            bool isUi = InterfaceCue(cue);
            if (paused && !isUi) return false;
            float interval = cue == FeedbackCue.EnemyHit ? .035f : .07f;
            if (lastPlayed.TryGetValue(cue, out float previous) && Time.unscaledTime - previous < interval) return false;
            var clip = bank != null ? bank.Clip(cue) : null; if (clip == null) return false;
            lastPlayed[cue] = Time.unscaledTime; counts[cue] = Count(cue) + 1;
            if (settings.effects > 0)
            {
                if (isUi) { ui.Stop(); ui.clip = clip; ui.volume = settings.effects * .5f; ui.Play(); }
                else
                {
                    int selected = -1;
                    for (int i = 0; i < VoiceLimit; i++) if (!voices[i].isPlaying) { selected = i; break; }
                    if (selected < 0)
                        for (int i = 0; i < VoiceLimit; i++)
                            if (selected < 0 || priorities[i] < priorities[selected] ||
                                (priorities[i] == priorities[selected] && voiceStarted[i] < voiceStarted[selected])) selected = i;
                    if (!voices[selected].isPlaying || Priority(cue) >= priorities[selected])
                    {
                        var source = voices[selected]; source.Stop(); source.clip = clip;
                        source.volume = 0;
                        // Keep telegraphs consistent and avoid consuming gameplay RNG.
                        bool vary = cue == FeedbackCue.Swing || cue == FeedbackCue.EnemyHit || cue == FeedbackCue.EnemySwing;
                        source.pitch = vary ? .94f + (counts[cue] * 3 % 5) * .03f : 1f;
                        if (listenerCamera == null) listenerCamera = Camera.main;
                        source.panStereo = listenerCamera == null ? 0 :
                            Mathf.Clamp((listenerCamera.WorldToViewportPoint(position).x - .5f) * 1.2f, -.55f, .55f);
                        priorities[selected] = Priority(cue); voiceStarted[selected] = Time.unscaledTime;
                        source.Play(); UpdateEffectsLevels();
                    }
                }
            }
            if (settings.impacts && PulseCue(cue)) Pulse(position, cue);
            return true;
        }
        static bool PulseCue(FeedbackCue cue) => cue == FeedbackCue.Dodge || cue == FeedbackCue.Avoid || cue == FeedbackCue.EnemyHit ||
            cue == FeedbackCue.PlayerHurt || cue == FeedbackCue.EnemyDeath || cue == FeedbackCue.BossDeath || cue == FeedbackCue.Heal ||
            cue == FeedbackCue.Collect || cue == FeedbackCue.Blessing || cue == FeedbackCue.RoomClear;
        static Color CueColor(FeedbackCue cue) => cue == FeedbackCue.PlayerHurt ? new Color(1, .3f, .25f) :
            cue == FeedbackCue.Heal ? new Color(.3f, 1, .55f) : cue == FeedbackCue.Collect || cue == FeedbackCue.RoomClear ? new Color(1, .8f, .3f) :
            cue == FeedbackCue.Dodge || cue == FeedbackCue.Avoid ? new Color(.5f, .85f, 1) : cue == FeedbackCue.Blessing ? new Color(.75f, .6f, 1) : Color.white;
        void Pulse(Vector2 position, FeedbackCue cue)
        {
            var ring = rings[nextRing++ % VisualLimit]; ring.Position = position; ring.Started = Time.time;
            ring.Front = false; ring.Line.loop = true; ring.Line.startWidth = ring.Line.endWidth = .035f;
            ring.Burst = cue == FeedbackCue.EnemyHit || cue == FeedbackCue.EnemyDeath ||
                cue == FeedbackCue.PlayerHurt || cue == FeedbackCue.BossDeath;
            ring.Duration = cue == FeedbackCue.BossDeath ? .65f : ring.Burst ? .2f : .3f;
            ring.Radius = cue == FeedbackCue.BossDeath ? 1.5f : .65f;
            ring.Color = ring.Burst && cue != FeedbackCue.PlayerHurt ? new Color(1,.75f,.28f) : CueColor(cue); ring.Active = true;
        }
        void Number(Vector2 position, string text, Color color)
        {
            if (!settings.impacts || paused) return;
            if (popups.Count == VisualLimit) popups.RemoveAt(0);
            popups.Add(new Popup { Position = position, Text = text, Color = color, Started = Time.time });
        }
        public static void Damage(Health health, int amount)
        {
            if (instance == null) return;
            var enemy = health.GetComponent<EnemyController>();
            instance.Impact(health, enemy, amount);
            var cue = health.Faction == Faction.Player ? (health.IsDead ? FeedbackCue.PlayerDeath : FeedbackCue.PlayerHurt) :
                health.IsDead ? (enemy != null && enemy.IsBoss ? FeedbackCue.BossDeath : FeedbackCue.EnemyDeath) : FeedbackCue.EnemyHit;
            instance.Number(health.transform.position, "−" + amount, health.Faction == Faction.Player ? new Color(1, .4f, .35f) : Color.white);
            Emit(cue, health.transform.position);
        }
        public static void Healing(Health health, int amount)
        {
            if (instance == null) return;
            instance.Number(health.transform.position, "+" + amount, new Color(.35f, 1, .6f)); Emit(FeedbackCue.Heal, health.transform.position);
        }
        void UpdateEffectsLevels()
        {
            if (paused) return;
            float totalWeight = 0;
            for (int i = 0; i < VoiceLimit; i++) if (voices[i] != null && voices[i].isPlaying) totalWeight += Mathf.Max(1, priorities[i]);
            for (int i = 0; i < VoiceLimit; i++)
                if (voices[i] != null) voices[i].volume = totalWeight > 0 && voices[i].isPlaying ?
                    settings.effects * .5f * Mathf.Max(1, priorities[i]) / totalWeight : 0;
        }
        void Update()
        {
            UpdateEffectsLevels();
            float master = settings.music * (paused ? .4f : 1) * (defeated ? 0 : 1);
            ambient.volume = Mathf.MoveTowards(ambient.volume, bossContext ? 0 : master * .4f, Time.unscaledDeltaTime * .35f);
            boss.volume = Mathf.MoveTowards(boss.volume, bossContext ? master * .5f : 0, Time.unscaledDeltaTime * .35f);
            if (dirty && Time.unscaledTime >= saveAt) SaveSettings();
            AnimateSparks();
            popups.RemoveAll(popup => Time.time - popup.Started > .65f);
            foreach (var ring in rings)
            {
                if (!ring.Active) { ring.Line.enabled = false; continue; }
                float t = (Time.time - ring.Started) / ring.Duration;
                ring.Line.enabled = t < 1;
                if (!ring.Line.enabled) { ring.Active = false; continue; }
                ring.Line.startColor = ring.Line.endColor = new Color(ring.Color.r, ring.Color.g, ring.Color.b, 1 - t);
                if (ring.Front) { DrawFront(ring,t); continue; }
                ring.Line.positionCount = 24;
                for (int i = 0; i < 24; i++)
                {
                    float angle = i * Mathf.PI * 2 / 24;
                    float radius = Mathf.Lerp(.12f, ring.Radius, t);
                    if (ring.Burst)
                    {
                        angle += .35f * t;
                        radius = i % 3 == 0 ? ring.Radius * (.8f + .6f*t) : ring.Radius * (.28f + .52f*t);
                    }
                    ring.Line.SetPosition(i, ring.Position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
                }
            }
        }
        void OnDestroy() { if (dirty) SaveSettings(); if (instance == this) instance = null; }
    }
}
