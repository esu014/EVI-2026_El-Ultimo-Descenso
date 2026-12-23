using System;
using System.Collections.Generic;
using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class RoomController : MonoBehaviour
    {
        [SerializeField] string displayName;
        [SerializeField] bool isBase;
        [SerializeField] bool requiresNarrative;
        [SerializeField] StoryFragmentId storyFragment;
        MemoryFragment fragment;
        public StoryFragmentId StoryFragment => storyFragment;
        [SerializeField] int memoryReward = 15;
        [SerializeField] EnemyController enemyPrefab;
        [SerializeField] EnemyController[] enemyVariants;
        [SerializeField] Transform[] enemySpawns;
        [SerializeField] RoomDoor[] doors;
        [SerializeField] MemoryPickup memoryPickup;
        [SerializeField] HealingPickup healingPickup;
        [SerializeField] BlessingAltar blessingAltar;
        readonly List<EnemyController> enemies = new List<EnemyController>();
        bool entered;
        readonly Dictionary<float,RoomNavigation> grids = new Dictionary<float,RoomNavigation>();
        internal RoomNavigation Navigation(float radius)
        {
            if (!grids.TryGetValue(radius, out var grid))
                grids.Add(radius, grid = new RoomNavigation(radius + .05f));
            return grid;
        }
        internal readonly List<InteractionPoint> Interactions = new List<InteractionPoint>();
        const float EntryBreathingRoom = .8f;
        const float AttackWarningSpacing = .35f;
        float nextAttackWarningAt;
        void OnEnable() => nextAttackWarningAt = Time.time + EntryBreathingRoom;
        // Warnings can overlap, but a group never starts every attack on the same physics tick.
        internal bool TryBeginAttackWarning()
        {
            if (IsCleared || !isActiveAndEnabled || Time.time < nextAttackWarningAt) return false;
            nextAttackWarningAt = Time.time + AttackWarningSpacing;
            return true;
        }
        GameObject generated;
        public bool WasEntered => entered;
        public RoomLayout Layout { get; private set; }
        public event Action<RoomController> Completed;
        public string DisplayName => displayName;
        public bool IsBase => isBase;
        public bool RequiresNarrative => requiresNarrative;
        public bool NarrativeAcknowledged { get; private set; }
        public bool AcknowledgeNarrative()
        {
            if (!requiresNarrative || NarrativeAcknowledged) return false;
            NarrativeAcknowledged = true; Refresh(); return true;
        }
        public bool IsCleared { get; private set; }
        const float HealingLifetime = 15f, MemoryLifetime = 20f;
        float clearedTime;
        RunSession currentSession;
        SpriteRenderer potion, crystal, blessing;
        public bool HealingExpired => !HealingClaimed && healingPickup != null && clearedTime >= HealingLifetime;
        public bool RewardExpired => !RewardClaimed && memoryPickup != null && clearedTime >= MemoryLifetime;

        internal bool HasMapLoot => IsCleared && ((memoryPickup != null && memoryReward > 0 && !RewardExpired && !RewardClaimed) ||
            (healingPickup != null && !HealingExpired && !HealingClaimed));
        internal bool HasMapAltar => IsCleared && blessingAltar != null && !BlessingClaimed;
        internal string MapRewards
        {
            get
            {
                if (!IsCleared) return "";
                var items = new List<string>();
                if (HasMapAltar) items.Add("Bendición");
                if (memoryPickup != null && memoryReward > 0 && !RewardExpired && !RewardClaimed) items.Add("Recuerdos");
                if (healingPickup != null && !HealingExpired && !HealingClaimed) items.Add("Poción");
                return string.Join(" · ", items);
            }
        }

        void Update() => AdvanceDrops(Time.deltaTime);
        internal void AdvanceDrops(float seconds)
        {
            if (!isActiveAndEnabled || !IsCleared || isBase || currentSession == null ||
                currentSession.Mode != RunMode.Playing || currentSession.CurrentRoom != this || seconds <= 0) return;
            bool hadPotion = !HealingExpired, hadCrystal = !RewardExpired;
            clearedTime += seconds;
            if ((hadPotion && HealingExpired) || (hadCrystal && RewardExpired)) currentSession.InvalidateMap();
            if (hadPotion && HealingExpired) healingPickup.gameObject.SetActive(false);
            if (hadCrystal && RewardExpired) memoryPickup.gameObject.SetActive(false);
            if (!HealingClaimed && !HealingExpired) RoomArt.Float(potion, clearedTime, HealingLifetime - clearedTime);
            if (!RewardClaimed && !RewardExpired) RoomArt.Float(crystal, clearedTime, MemoryLifetime - clearedTime);
            if (!BlessingClaimed) RoomArt.Float(blessing, clearedTime);
        }

        public bool RewardClaimed { get; private set; }
        public bool HealingClaimed { get; private set; }
        public int HealingAmount => healingPickup != null ? healingPickup.Amount : 0;
        public Vector2 HealingPosition => healingPickup != null ? (Vector2)healingPickup.transform.position : Vector2.zero;
        public bool BlessingClaimed { get; private set; }
        public int MemoryReward => memoryReward;
        public Vector2 RewardPosition => memoryPickup != null ? (Vector2)memoryPickup.transform.position : Vector2.zero;
        public IReadOnlyList<EnemyController> Enemies => enemies;
        public IReadOnlyList<RoomDoor> Doors => doors;
        public EnemyController LivingBoss
        {
            get
            {
                foreach (var enemy in enemies)
                    if (enemy != null && enemy.IsBoss && !enemy.GetComponent<Health>().IsDead) return enemy;
                return null;
            }
        }

        public void Configure(RoomLayout layout, EnemyController[] variants, Sprite square, Material material, bool hazards)
        {
            Layout = layout;
            var floor = transform.Find("Suelo");
            if (floor != null) floor.GetComponent<SpriteRenderer>().color = layout.region == 1 ? new Color(.13f, .17f, .2f) : new Color(.09f, .11f, .19f);
            displayName = (layout.region == 1 ? "Umbral · " : "Profundidades · ") + layout.title;
            enemyVariants = variants;
            generated = new GameObject("Distribución del intento"); generated.transform.SetParent(transform, false);
            foreach (var obstacle in layout.obstacles)
                Visual("Obstáculo", obstacle.position, obstacle.size, new Color(.3f, .39f, .42f)).AddComponent<BoxCollider2D>();
            var points = variants.Length == 1 ? new[] { new Vector2(4, 0) } : layout.spawnPoints;
            enemySpawns = new Transform[variants.Length];
            for (int i = 0; i < variants.Length; i++)
            {
                var point = new GameObject("Aparición " + i).transform; point.SetParent(generated.transform, false); point.localPosition = points[i]; enemySpawns[i] = point;
            }
            if (hazards && layout.region == 2)
                foreach (var point in layout.traps)
                {
                    var trap = Visual("Pinchos", point, new Vector2(2.2f, 1.2f), new Color(.28f, .36f, .43f)); trap.AddComponent<SpikeTrap>();
                }
            GameObject Visual(string name, Vector2 point, Vector2 size, Color color)
            {
                var go = new GameObject(name); go.transform.SetParent(generated.transform, false);
                go.transform.localPosition = point; go.transform.localScale = size;
                var renderer = go.AddComponent<SpriteRenderer>(); renderer.sprite = square; renderer.sharedMaterial = material; renderer.color = color;
                return go;
            }
        }
        public void RefreshDoors()
        {
            foreach (var door in doors) door.SetOpen(isBase || (IsCleared && (!requiresNarrative || NarrativeAcknowledged)));
        }
        public void Enter(Health player, RunSession session)
        {
            if (!entered)
            {
                currentSession = session;
                NordicArt.Decorate(this, session.CurrentRoomIndex);
                potion = RoomArt.Place(healingPickup, RoomArt.Item.Healing, 1.06f);
                crystal = RoomArt.Place(memoryPickup, RoomArt.Item.Memories, 1.1f);
                blessing = RoomArt.Place(blessingAltar, RoomArt.Item.Blessing, 1.14f);
                RoomArt.Float(potion, 0);
                RoomArt.Float(crystal, 0);
                RoomArt.Float(blessing, 0);
                entered = true;
                if (!isBase)
                    for (int i = 0; i < enemySpawns.Length; i++)
                    {
                        var prefab = enemyVariants != null && i < enemyVariants.Length && enemyVariants[i] != null ? enemyVariants[i] : enemyPrefab;
                        var enemy = Instantiate(prefab, enemySpawns[i].position, Quaternion.identity, transform);
                        enemy.SetTarget(player);
                        enemy.BindEncounter(this);
                        var vitality = enemy.GetComponent<Health>();
                        if (!enemy.IsBoss && RunPlan.RegionOf(session.CurrentRoomIndex) == 2)
                            vitality.RestoreFull(Mathf.CeilToInt(vitality.Maximum * 1.25f));
                        vitality.Died += CheckCompleted;
                        enemies.Add(enemy);
                    }
                IsCleared = isBase || enemies.Count == 0;
            }
            if (storyFragment != StoryFragmentId.None && fragment == null)
            {
                var marker = new GameObject("Fragmento de historia"); marker.transform.SetParent(transform, false);
                marker.transform.localPosition = new Vector2(-4, -2.5f);
                var visual = marker.AddComponent<SpriteRenderer>();
                var floor = transform.Find("Suelo").GetComponent<SpriteRenderer>();
                visual.sprite = RoomArt.Icon(RoomArt.Item.Story) ?? floor.sprite;
                visual.sharedMaterial = floor.sharedMaterial;
                visual.sortingOrder = 2;
                fragment = marker.AddComponent<MemoryFragment>(); fragment.Bind(this, storyFragment, session);
            }
            GetComponentsInChildren(true, Interactions);
            if (memoryPickup != null) memoryPickup.Bind(session);
            if (healingPickup != null) healingPickup.Bind(session);
            foreach (var trap in GetComponentsInChildren<SpikeTrap>(true)) trap.Bind(this, player);
            Refresh();
        }
        void CheckCompleted()
        {
            if (IsCleared) return;
            foreach (var enemy in enemies) if (enemy != null && !enemy.GetComponent<Health>().IsDead) return;
            IsCleared = true;
            foreach (var enemy in enemies) if (enemy != null) enemy.ClearProjectiles();
            Refresh(); Completed?.Invoke(this);
        }
        public bool ClaimMemories()
        {
            if (isBase || !IsCleared || RewardClaimed || RewardExpired) return false;
            RewardClaimed = true; Refresh(); return true;
        }
        public bool ClaimHealing()
        {
            if (isBase || healingPickup == null || !IsCleared || HealingClaimed || HealingExpired) return false;
            HealingClaimed = true; Refresh(); return true;
        }
        public bool ClaimBlessing()
        {
            if (blessingAltar == null || !IsCleared || BlessingClaimed) return false;
            BlessingClaimed = true; Refresh(); return true;
        }
        public void ResetForAttempt()
        {
            foreach (var enemy in enemies)
                if (enemy != null)
                {
                    enemy.GetComponent<Health>().Died -= CheckCompleted;
                    enemy.gameObject.SetActive(false);
                    Destroy(enemy.gameObject);
                }
            grids.Clear(); Interactions.Clear();
            enemies.Clear(); entered = false; IsCleared = false; Layout = null;
            if (generated != null) { generated.SetActive(false); Destroy(generated); generated = null; }
            if (blessingAltar != null) blessingAltar.ResetOffers();
            clearedTime = 0;
            RewardClaimed = HealingClaimed = BlessingClaimed = NarrativeAcknowledged = false;
            Refresh();
        }
        void Refresh()
        {
            if (currentSession != null) currentSession.InvalidateMap();
            RefreshDoors();
            if (fragment != null) fragment.gameObject.SetActive(IsCleared);
            if (IsCleared) foreach (var trap in GetComponentsInChildren<SpikeTrap>(true)) trap.Disarm();
            if (memoryPickup != null) memoryPickup.gameObject.SetActive(IsCleared && !RewardClaimed && !RewardExpired && memoryReward > 0 && !isBase);
            if (healingPickup != null) healingPickup.gameObject.SetActive(IsCleared && !HealingClaimed && !HealingExpired && !isBase);
            if (blessingAltar != null) blessingAltar.gameObject.SetActive(IsCleared && !BlessingClaimed);
            foreach (var seal in GetComponentsInChildren<BindingSeal>(true)) seal.gameObject.SetActive(IsCleared);
        }
        void OnDestroy()
        {
            foreach (var enemy in enemies)
                if (enemy != null) enemy.GetComponent<Health>().Died -= CheckCompleted;
        }
    }
}
