using System.Collections.Generic;
using UnityEngine;

namespace ElUltimoDescenso
{
    [RequireComponent(typeof(Health))]
    public sealed class MeleeAttack : MonoBehaviour
    {
        [SerializeField, Min(1)] int damage = 25;
        [SerializeField, Min(.1f)] float reach = 1.65f;
        [SerializeField, Range(1, 360)] float arc = 110;
        [SerializeField, Min(.01f)] float duration = .18f;
        [SerializeField, Min(0)] float recovery = .25f;
        [SerializeField] Color color = new Color(1, .75f, .25f, .85f);
        Health owner;
        float activeUntil, readyAt;
        LineRenderer trace, echoTrace;
        float echoVisibleUntil;
        bool echoEnabled;
        struct PendingEcho
        {
            public Vector2 origin, direction;
            public float at, radius, angle;
            public int damage;
            public bool frost;
        }
        readonly List<PendingEcho> echoes = new List<PendingEcho>();
        public bool EchoEnabled
        {
            get => echoEnabled;
            set { echoEnabled = value; if (!value) ClearEchoes(); }
        }
        void ClearEchoes()
        {
            echoes.Clear();
            if (echoTrace != null) echoTrace.enabled = false;
            echoVisibleUntil = 0;
        }
        internal Vector2 SwingOrigin { get; private set; }
        internal Vector2 SwingDirection { get; private set; }
        internal float SwingProgress => 1 - Mathf.Clamp01((activeUntil - Time.time) / duration);
        public bool IsActive => Time.time < activeUntil;
        public float CooldownRemaining => Mathf.Max(0, readyAt - Time.time);
        public float Recharge => 1f - Mathf.Clamp01(CooldownRemaining / (duration + recovery));
        public bool IsReady => Time.time >= readyAt;
        public float Reach => reach;
        public float Arc => arc;
        public int Damage => damage + PermanentBonusDamage + BonusDamage;
        public int PermanentBonusDamage { get; private set; }
        public void SetPermanentBonusDamage(int amount) => PermanentBonusDamage = Mathf.Max(0, amount);
        public int BonusDamage { get; private set; }
        public bool AppliesFrost { get; set; }
        public void SetBonusDamage(int amount) => BonusDamage = Mathf.Max(0, amount);
        public void ResetAttack()
        {
            activeUntil = readyAt = Time.time; ClearEchoes();
            if (trace != null) trace.enabled = false;
        }

        void Awake()
        {
            owner = GetComponent<Health>();
            trace = PrototypeVisuals.NewLine("Hacha - área del golpe", transform, color, .07f);
            trace.enabled = false;
            echoTrace = PrototypeVisuals.NewLine("Eco del hacha", transform, new Color(.55f, .85f, 1, .6f), .045f);
            echoTrace.enabled = false;
        }

        void Update()
        {
            if (trace != null) trace.enabled = IsActive && !owner.IsDead;
            if (owner.IsDead) { ClearEchoes(); return; }
            for (int i = 0; i < echoes.Count;)
            {
                var echo = echoes[i];
                if (Time.time < echo.at) { i++; continue; }
                echoes.RemoveAt(i);
                GameFeedback.Emit(FeedbackCue.Echo, echo.origin);
                Resolve(echo.origin, echo.direction, echo.radius, echo.angle, echo.damage, owner, echo.frost);
                PrototypeVisuals.DrawSector(echoTrace, echo.origin, echo.direction, echo.radius, echo.angle);
                echoVisibleUntil = Time.time + duration;
            }
            echoTrace.enabled = Time.time < echoVisibleUntil;
        }
        void OnDisable() => ResetAttack();

        public bool TryAttack(Vector2 direction)
        {
            if (owner.IsDead || !IsReady || direction.sqrMagnitude < .001f) return false;
            direction.Normalize();
            Vector2 origin = transform.position;
            SwingOrigin = origin;
            SwingDirection = direction;
            activeUntil = Time.time + duration;
            readyAt = activeUntil + recovery;
            GameFeedback.Emit(owner.Faction == Faction.Player ? FeedbackCue.Swing : FeedbackCue.EnemySwing, origin);
            Resolve(origin, direction, reach, arc, Damage, owner, AppliesFrost);
            if (EchoEnabled)
                echoes.Add(new PendingEcho { origin = origin, direction = direction, radius = reach, angle = arc,
                    damage = Mathf.Max(1, Mathf.CeilToInt(Damage * .5f)), frost = AppliesFrost, at = Time.time + .55f });
            PrototypeVisuals.DrawSector(trace, origin, direction, reach, arc);
            trace.enabled = true;
            return true;
        }

        static readonly List<RaycastHit2D> sight = new List<RaycastHit2D>(12);
        public static bool HasLineOfSight(Vector2 origin, Vector2 target)
        {
            Physics2D.Linecast(origin, target, RoomNavigation.SolidFilter, sight);
            foreach (var hit in sight)
                if (!hit.collider.isTrigger && hit.collider.GetComponentInParent<Health>() == null)
                    return false;
            return true;
        }

        public static int Resolve(Vector2 origin, Vector2 direction, float radius, float angle, int amount, Health source, bool applyFrost = false)
        {
            int damaged = 0;
            var visited = new HashSet<Health>();
            foreach (var collider in Physics2D.OverlapCircleAll(origin, radius))
            {
                var target = collider.GetComponentInParent<Health>();
                if (target == null || target == source || target.Faction == source.Faction || !visited.Add(target)) continue;
                Vector2 offset = (Vector2)target.transform.position - origin;
                if (Vector2.Angle(direction, offset) > angle * .5f) continue;
                if (!HasLineOfSight(origin, target.transform.position)) continue;
                if (target.TakeDamage(amount))
                {
                    damaged++;
                    if (applyFrost && source.Faction == Faction.Player)
                        target.GetComponent<EnemyController>()?.ApplyFrost();
                }
            }
            return damaged;
        }
    }
}
