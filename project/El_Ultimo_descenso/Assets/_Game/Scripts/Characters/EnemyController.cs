using System.Collections.Generic;
using UnityEngine;

namespace ElUltimoDescenso
{
    public enum EnemyKind { Warrior, SpectralWatcher, ThresholdCustodian, ArmoredGuardian, BindingGuardian }
    public enum CustodianPattern { FrontalStrike, Charge, Wave }

    [RequireComponent(typeof(ActorMotor), typeof(MeleeAttack), typeof(Health))]
    public sealed class EnemyController : MonoBehaviour
    {
        public enum Phase { Pursuit, Preparation, Execution, Recovery, Defeated }
        [SerializeField] Health target;
        [SerializeField] EnemyKind kind;
        [SerializeField, Min(.1f)] float speed = 2.3f;
        [SerializeField, Min(.1f)] float preparation = .65f;
        [SerializeField, Min(.1f)] float recovery = .8f;
        [SerializeField] EnemyProjectile projectilePrefab;
        [SerializeField, Min(1)] float firingRange = 7;
        [SerializeField, Min(.1f)] float wavePreparation = .8f;
        [SerializeField, Min(.1f)] float chargePreparation = .9f;
        [SerializeField, Min(.1f)] float chargeSpeed = 10;
        [SerializeField, Min(.1f)] float chargeDistance = 6;
        ActorMotor motor;
        MeleeAttack attack;
        Health health;
        Rigidbody2D body;
        float windupDuration;
        internal float WindupProgress => State == Phase.Preparation && windupDuration > 0
            ? 1 - Mathf.Clamp01((phaseUntil - Time.time) / windupDuration) : 0;
        float phaseUntil, nextPathAt, repositionUntil, chargeRemaining;
        bool chargeHit, followUpSweep;
        float slowedUntil;
        public bool IsSlowed => !health.IsDead && Time.time < slowedUntil;
        public float MovementMultiplier => IsSlowed ? .6f : 1;
        public bool ApplyFrost()
        {
            if (IsBoss || health.IsDead) return false;
            slowedUntil = Time.time + 2; return true;
        }
        Vector2 lockedDirection = Vector2.left;
        RoomController encounter;
        public void BindEncounter(RoomController room) => encounter = room;
        RoomNavigation navigation;
        readonly List<Vector2> path = new List<Vector2>(32);
        readonly List<RaycastHit2D> sweep = new List<RaycastHit2D>(12);
        CircleCollider2D shape;
        readonly List<EnemyProjectile> projectiles = new List<EnemyProjectile>();
        int waypoint;
        LineRenderer warning, safeGap;
        int waveNumber;
        public Vector2 WaveGapDirection { get; private set; }
        bool UsesWave => kind == EnemyKind.BindingGuardian && CurrentPattern == CustodianPattern.Wave;
        public Phase State { get; private set; }
        public EnemyKind Kind => kind;
        bool UsesCharge => CurrentPattern == CustodianPattern.Charge;
        public bool IsEnraged => IsBoss && health != null &&
            !health.IsDead && health.Current * 2 <= health.Maximum;
        public bool IsBoss => kind == EnemyKind.ThresholdCustodian || kind == EnemyKind.BindingGuardian;
        public CustodianPattern CurrentPattern { get; private set; }
        public Vector2 Facing { get; private set; } = Vector2.left;
        public Vector2 LockedDirection => lockedDirection;
        public float BodyRadius => shape.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);

        void Awake()
        {
            motor = GetComponent<ActorMotor>(); attack = GetComponent<MeleeAttack>(); health = GetComponent<Health>();
            shape = GetComponent<CircleCollider2D>();
            body = GetComponent<Rigidbody2D>();
            warning = PrototypeVisuals.NewLine("Aviso de ataque", transform,
                kind == EnemyKind.SpectralWatcher ? new Color(.3f, .85f, 1) : new Color(1, .35f, .3f), .055f);
            warning.enabled = false;
            safeGap = PrototypeVisuals.NewLine("Hueco de oleada", transform, new Color(.3f, 1, .6f), .09f);
            safeGap.enabled = false;
            health.Died += OnDied;
        }
        void OnEnable()
        {
            if (health != null && !health.IsDead)
            {
                State = Phase.Pursuit; nextPathAt = 0; waypoint = 0;
                repositionUntil = Time.time + .4f;
                // Re-entering a room always gives a fresh warning, never an expired wind-up.
                if (warning != null) warning.enabled = false;
            }
        }
        public void SetTarget(Health value) => target = value;
        void Update()
        {
            warning.enabled = State == Phase.Preparation && target != null && !target.IsDead && !health.IsDead;
            safeGap.enabled = warning.enabled && UsesWave;
            if (!warning.enabled) return;
            Vector2 origin = body.position;
            if (kind == EnemyKind.SpectralWatcher)
            {
                warning.positionCount = 2;
                warning.SetPosition(0, origin);
                warning.SetPosition(1, origin + lockedDirection * firingRange);
            }
            else if (UsesWave)
            {
                PrototypeVisuals.DrawSector(warning, origin, lockedDirection, 8, 160);
                PrototypeVisuals.DrawSector(safeGap, origin, WaveGapDirection, 8, 44);
            }
            else if (UsesCharge)
            {
                Vector2 side = new Vector2(-lockedDirection.y, lockedDirection.x) * BodyRadius;
                Vector2 end = origin + lockedDirection * chargeDistance;
                warning.positionCount = 5;
                warning.SetPosition(0,origin+side); warning.SetPosition(1,end+side);
                warning.SetPosition(2,end-side); warning.SetPosition(3,origin-side);
                warning.SetPosition(4,origin+side);
            }
            else PrototypeVisuals.DrawSector(warning, origin, lockedDirection, attack.Reach, attack.Arc);
        }
        void FixedUpdate()
        {
            if (health.IsDead || target == null || target.IsDead) return;
            Vector2 delta = (Vector2)target.transform.position - body.position;
            switch (State)
            {
                case Phase.Pursuit:
                    Pursue(delta);
                    break;
                case Phase.Preparation:
                    if (Time.time >= phaseUntil) Execute();
                    break;
                case Phase.Execution:
                    if (UsesCharge) StepCharge();
                    else if (UsesWave)
                    {
                        projectiles.RemoveAll(projectile => projectile == null || projectile.IsSpent);
                        if (projectiles.Count == 0) FinishAttack();
                        else if (delta.magnitude > attack.Reach - .15f)
                        {
                            // Close the distance without launching another attack into the safe gap.
                            Facing = delta.normalized;
                            Navigate(delta);
                        }
                    }
                    else if (!attack.IsActive) FinishAttack();
                    break;
                case Phase.Recovery:
                    if (kind == EnemyKind.SpectralWatcher && delta.magnitude < 3.5f) Navigate(-delta);
                    if (Time.time >= phaseUntil)
                    {
                        State = Phase.Pursuit; repositionUntil = Time.time + .4f;
                    }
                    break;
            }
        }
        void Pursue(Vector2 delta)
        {
            if (delta.sqrMagnitude > .001f) Facing = delta.normalized;
            if (kind == EnemyKind.SpectralWatcher) { WatcherPursuit(delta); return; }
            if (kind == EnemyKind.ArmoredGuardian)
            {
                bool clear = ClearCorridor(delta);
                if (clear && delta.sqrMagnitude <= chargeDistance * chargeDistance)
                {
                    CurrentPattern = delta.magnitude <= attack.Reach
                        ? CustodianPattern.FrontalStrike : CustodianPattern.Charge;
                    Prepare();
                }
                else Navigate(delta, clear);
                return;
            }
            float range = UsesCharge || UsesWave ? 8 : attack.Reach - .15f;
            if (delta.magnitude < range && MeleeAttack.HasLineOfSight(body.position, target.transform.position)) Prepare();
            else Navigate(delta);
        }
        void WatcherPursuit(Vector2 delta)
        {
            bool visible = MeleeAttack.HasLineOfSight(body.position, target.transform.position);
            if (!visible || delta.magnitude > firingRange) { Navigate(delta); return; }
            if (delta.magnitude < 3 && Time.time < repositionUntil) { Navigate(-delta); return; }
            Prepare();
        }
        void Prepare()
        {
            if (encounter != null && !encounter.TryBeginAttackWarning()) return;
            lockedDirection = Facing; State = Phase.Preparation;
            if (UsesWave) WaveGapDirection = Rotate(lockedDirection, GapAngle);
            GameFeedback.Emit(UsesWave ? FeedbackCue.WarningWave : UsesCharge ? FeedbackCue.WarningCharge :
                kind == EnemyKind.SpectralWatcher ? FeedbackCue.WarningShot : FeedbackCue.WarningMelee, body.position);
            float windup = UsesWave ? wavePreparation : UsesCharge ? chargePreparation : preparation;
            if (kind == EnemyKind.BindingGuardian && IsEnraged) windup *= .85f;
            if (followUpSweep) windup = .35f;
            windupDuration = windup;
            phaseUntil = Time.time + windup;
        }
        void Execute()
        {
            if (kind == EnemyKind.SpectralWatcher)
            {
                GameFeedback.Emit(FeedbackCue.Shot, body.position);
                if (projectilePrefab != null)
                {
                    projectiles.RemoveAll(projectile => projectile == null);
                    var projectile = Instantiate(projectilePrefab, body.position, Quaternion.identity, transform.parent);
                    projectile.Launch(health, lockedDirection); projectiles.Add(projectile);
                }
                FinishAttack();
            }
            else if (UsesWave)
            {
                GameFeedback.Emit(FeedbackCue.Wave, body.position);
                GameFeedback.Shock(body.position, 2.4f, lockedDirection, GapAngle);
                if (projectilePrefab != null)
                    for (int angle = -80; angle <= 80; angle += 8)
                    {
                        // Keep the nearest shots 40 degrees from the telegraphed escape direction.
                        if (Mathf.Abs(angle - GapAngle) < 40) continue;
                        Vector2 direction = Rotate(lockedDirection, angle);
                        var shot = Instantiate(projectilePrefab, body.position, Quaternion.identity, transform.parent);
                        shot.Launch(health, direction); projectiles.Add(shot);
                    }
                waveNumber++; State = Phase.Execution;
            }
            else if (UsesCharge)
            {
                GameFeedback.Emit(FeedbackCue.Charge, body.position);
                chargeRemaining = chargeDistance; chargeHit = false; State = Phase.Execution;
            }
            else if (attack.TryAttack(lockedDirection))
            {
                State = Phase.Execution;
                if (kind == EnemyKind.ThresholdCustodian) GameFeedback.Shock(body.position, attack.Reach, Vector2.zero);
            }
        }
        int GapAngle => waveNumber % 3 == 0 ? 0 : waveNumber % 3 == 1 ? -40 : 40;
        static Vector2 Rotate(Vector2 direction, float angle) => Quaternion.Euler(0, 0, angle) * direction;
        void StepCharge()
        {
            float step = Mathf.Min(chargeRemaining, chargeSpeed * MovementMultiplier * Time.fixedDeltaTime);
            Vector2 from = body.position;
            motor.Move(lockedDirection * step, true, false);
            float travelled = Vector2.Distance(from, body.position);
            if (!chargeHit)
            {
                Physics2D.CircleCast(from, BodyRadius, lockedDirection, RoomNavigation.SolidFilter, sweep, travelled);
                foreach (var hit in sweep)
                    if (hit.collider.GetComponentInParent<Health>() == target &&
                        MeleeAttack.HasLineOfSight(from, target.transform.position))
                    {
                        // Contact is resolved once, including when a dodge avoids the damage.
                        target.TakeDamage(kind == EnemyKind.ArmoredGuardian ? 35 : attack.Damage); chargeHit = true; break;
                    }
            }
            chargeRemaining -= travelled;
            if (chargeRemaining <= .01f || travelled < step - .01f) FinishAttack();
        }
        void FinishAttack()
        {
            if (!IsBoss)
            {
                State = Phase.Recovery;
                phaseUntil = Time.time + recovery;
                return;
            }

            // Offer a second, separately aimed sweep only if Björn stayed close.
            if (kind == EnemyKind.ThresholdCustodian && IsEnraged && !followUpSweep &&
                CurrentPattern == CustodianPattern.FrontalStrike && !target.IsDead)
            {
                Vector2 delta = (Vector2)target.transform.position - body.position;
                if (delta.magnitude < attack.Reach - .15f && MeleeAttack.HasLineOfSight(body.position, target.transform.position))
                {
                    followUpSweep = true;
                    State = Phase.Pursuit;
                    Pursue(delta);
                    return;
                }
            }
            followUpSweep = false;
            if (kind == EnemyKind.ThresholdCustodian && CurrentPattern == CustodianPattern.Charge)
            {
                CurrentPattern = CustodianPattern.FrontalStrike;
                State = Phase.Recovery;
                phaseUntil = Time.time + .35f;
                return;
            }
            if (CurrentPattern == CustodianPattern.FrontalStrike)
                CurrentPattern = kind == EnemyKind.BindingGuardian ? CustodianPattern.Wave : CustodianPattern.Charge;
            else if (UsesWave && IsEnraged)
                CurrentPattern = CustodianPattern.Charge;
            else
                CurrentPattern = CustodianPattern.FrontalStrike;
            State = Phase.Pursuit;
            if (!target.IsDead) Pursue((Vector2)target.transform.position - body.position);
        }
        bool ClearCorridor(Vector2 delta)
        {
            Physics2D.CircleCast(body.position, BodyRadius + .05f, delta.normalized, RoomNavigation.SolidFilter, sweep, delta.magnitude);
            foreach (var hit in sweep)
            {
                if (hit.collider.isTrigger || hit.collider.GetComponentInParent<Health>() != null) continue;
                // A charge can end against a wall. Allow moving away from that contact.
                if (hit.distance == 0 &&
                    Vector2.Dot(hit.collider.ClosestPoint(body.position) - body.position, delta) <= 0) continue;
                return false;
            }
            return true;
        }
        void Navigate(Vector2 delta) => Navigate(delta, ClearCorridor(delta));
        void Navigate(Vector2 delta, bool clear)
        {
            if (delta.sqrMagnitude < .001f) return;
            Vector2 direction = delta.normalized;
            if (!clear)
            {
                if (Time.time >= nextPathAt)
                {
                    if (navigation == null) navigation = encounter != null
                        ? encounter.Navigation(BodyRadius) : new RoomNavigation(BodyRadius + .05f);
                    navigation.FindPath(body.position, body.position + delta, path);
                    waypoint = 0; nextPathAt = Time.time + .4f;
                }
                while (waypoint < path.Count && Vector2.Distance(body.position, path[waypoint]) < .15f) waypoint++;
                if (waypoint >= path.Count) return;
                direction = (path[waypoint] - body.position).normalized;
            }
            motor.Move(direction * (speed * MovementMultiplier * Time.fixedDeltaTime));
        }
        void OnDied() { State = Phase.Defeated; warning.enabled = false; safeGap.enabled = false; }
        public void ClearProjectiles()
        {
            foreach (var projectile in projectiles) if (projectile != null) projectile.Despawn();
            projectiles.Clear();
        }
        void OnDisable() { slowedUntil = 0; ClearProjectiles(); if (warning != null) warning.enabled = false; if (safeGap != null) safeGap.enabled = false; }
        void OnDestroy() { if (health != null) health.Died -= OnDied; }
    }
}
