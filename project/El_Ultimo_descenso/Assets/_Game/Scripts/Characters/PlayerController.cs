using UnityEngine;
using UnityEngine.InputSystem;

namespace ElUltimoDescenso
{
    [RequireComponent(typeof(ActorMotor), typeof(MeleeAttack), typeof(Health))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField, Min(.1f)] float speed = 4.5f;
        [SerializeField, Min(.1f)] float dodgeSpeed = 12;
        [SerializeField, Min(.01f)] float dodgeDuration = .24f;
        [SerializeField, Min(0)] float invulnerableDuration = .15f;
        [SerializeField, Min(0)] float dodgeRecovery = .65f;
        [SerializeField, Range(0, 1)] float attackMoveMultiplier = .55f;
        ActorMotor motor;
        MeleeAttack attack;
        Health health;
        Camera worldCamera;
        Vector2 movement, aim = Vector2.right, dodgeDirection;
        float dodgeRemaining, recoveryRemaining, dodgeElapsed;
        bool dodgeRequested, waitForAttackRelease;
        public bool ControlsEnabled { get; set; } = true;
        public bool IsDodging => dodgeRemaining > 0;
        public float DodgeCooldown => Mathf.Max(0, dodgeRemaining + recoveryRemaining);
        public Vector2 Aim => aim;
        public bool HasQuickStep { get; private set; }
        public float DodgeRecovery => dodgeRecovery * (HasQuickStep ? .6f : 1);
        public void SetQuickStep(bool enabled)
        {
            float previous = DodgeRecovery;
            HasQuickStep = enabled;
            if (previous > 0) recoveryRemaining *= DodgeRecovery / previous;
        }

        void Awake()
        {
            motor = GetComponent<ActorMotor>(); attack = GetComponent<MeleeAttack>();
            health = GetComponent<Health>(); worldCamera = Camera.main;
        }

        void Update()
        {
            if (!ControlsEnabled || health.IsDead || Time.timeScale == 0) { movement = Vector2.zero; dodgeRequested = false; return; }
            var keyboard = Keyboard.current;
            movement = Vector2.zero;
            if (keyboard != null)
            {
                movement = new Vector2((keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                    (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0)).normalized;
                dodgeRequested |= keyboard.spaceKey.wasPressedThisFrame;
            }
            var mouse = Mouse.current;
            if (mouse != null && worldCamera != null)
            {
                Vector2 delta = (Vector2)worldCamera.ScreenToWorldPoint(mouse.position.ReadValue()) - (Vector2)transform.position;
                if (delta.sqrMagnitude > .001f) aim = delta.normalized;
                if (!mouse.leftButton.isPressed) waitForAttackRelease = false;
                if (!waitForAttackRelease && mouse.leftButton.isPressed && !IsDodging && !dodgeRequested) attack.TryAttack(aim);
            }
        }

        void FixedUpdate()
        {
            if (!ControlsEnabled || health.IsDead) { health.DodgeInvulnerable = false; return; }
            if (dodgeRequested)
            {
                if (!IsDodging && recoveryRemaining <= 0 && !attack.IsActive)
                {
                    dodgeDirection = movement.sqrMagnitude > .01f ? movement : aim;
                    dodgeRemaining = dodgeDuration;
                    dodgeElapsed = 0;
                    GameFeedback.Emit(FeedbackCue.Dodge, transform.position);
                }
                dodgeRequested = false;
            }
            if (IsDodging)
            {
                health.DodgeInvulnerable = dodgeElapsed < Mathf.Min(invulnerableDuration, dodgeDuration);
                float step = Mathf.Min(Time.fixedDeltaTime, dodgeRemaining);
                motor.Move(dodgeDirection * (dodgeSpeed * step), true);
                dodgeElapsed += step;
                dodgeRemaining = Mathf.Max(0, dodgeRemaining - step);
                if (!IsDodging) { health.DodgeInvulnerable = false; recoveryRemaining = DodgeRecovery; }
            }
            else
            {
                health.DodgeInvulnerable = false;
                recoveryRemaining = Mathf.Max(0, recoveryRemaining - Time.fixedDeltaTime);
                motor.Move(movement * (speed * (attack.IsActive ? attackMoveMultiplier : 1) * Time.fixedDeltaTime));
            }
        }

        public void SuppressAttackUntilRelease() => waitForAttackRelease = true;

        public void ResetMotion(Vector2 position)
        {
            movement = Vector2.zero; dodgeRequested = false;
            dodgeRemaining = recoveryRemaining = dodgeElapsed = 0;
            health.DodgeInvulnerable = false;
            // Teleports must update the Transform too: interactions run before the next physics step.
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            var body = GetComponent<Rigidbody2D>();
            body.position = position; body.linearVelocity = Vector2.zero;
            aim = Vector2.right; attack.ResetAttack(); SuppressAttackUntilRelease();
        }

        void OnDisable() { if (health != null) health.DodgeInvulnerable = false; }
    }
}
