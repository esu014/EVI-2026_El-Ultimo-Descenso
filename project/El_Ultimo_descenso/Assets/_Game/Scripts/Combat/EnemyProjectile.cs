using UnityEngine;
using System.Collections.Generic;

namespace ElUltimoDescenso
{
    // Explicit swept collision prevents a fast projectile from tunnelling through thin walls.
    public sealed class EnemyProjectile : MonoBehaviour
    {
        [SerializeField, Min(.01f)] float radius = .12f;
        [SerializeField, Min(.1f)] float speed = 7;
        [SerializeField, Min(.1f)] float lifetime = 3;
        [SerializeField, Min(1)] int damage = 25;
        // All casts are synchronous and finish before any damage callback can launch another shot.
        static readonly List<RaycastHit2D> hits = new List<RaycastHit2D>(16);
        Health source;
        SpriteRenderer flame;
        FlameArt.Hue hue;
        void Update()
        {
            if (flame != null) flame.sprite = FlameArt.Frame(hue, Time.time);
        }
        Vector2 direction;
        float remaining;
        public bool IsSpent { get; private set; }
        public Vector2 Direction => direction;
        internal float LaunchSpeed => speed;
        public void Launch(Health owner, Vector2 heading)
        {
            source = owner; direction = heading.normalized; remaining = lifetime;
            if (source == null || source.IsDead || direction.sqrMagnitude < .5f) { Despawn(); return; }
            if (!TryGetComponent(out flame)) return;
            hue = owner.TryGetComponent<EnemyController>(out var enemy) && enemy.Kind == EnemyKind.BindingGuardian
                ? FlameArt.Hue.Violet : FlameArt.Hue.Ice;
            flame.color = Color.white;
            flame.sprite = FlameArt.Frame(hue, Time.time);
            flame.transform.rotation = Quaternion.FromToRotation(Vector3.right, direction);
        }
        void FixedUpdate() => Step(Time.fixedDeltaTime);
        internal void Step(float seconds)
        {
            if (IsSpent || seconds <= 0) return;
            if (source == null || remaining <= 0) { Despawn(); return; }
            float distance = speed * Mathf.Min(seconds, remaining);
            Vector2 origin = transform.position;
            Collider2D impact = null; float nearest = distance + .001f;
            Physics2D.CircleCast(origin, radius, direction, RoomNavigation.SolidFilter, hits, distance);
            foreach (var hit in hits)
            {
                var collider = hit.collider;
                if (collider.isTrigger) continue;
                var actor = collider.GetComponentInParent<Health>();
                if (actor != null && (actor == source || actor.Faction == source.Faction || actor.IsDead)) continue;
                // Cover wins a tie when both colliders touch the leading edge of the flame.
                if (hit.distance < nearest || (actor == null && Mathf.Approximately(hit.distance,nearest)))
                { nearest = hit.distance; impact = collider; }
            }
            if (impact != null)
            {
                transform.position = origin + direction * nearest;
                var actor = impact.GetComponentInParent<Health>();
                if (actor != null) actor.TakeDamage(damage);
                else GameFeedback.Emit(FeedbackCue.WallHit, transform.position);
                Despawn(); return;
            }
            transform.position = origin + direction * distance;
            remaining -= seconds;
            if (remaining <= 0) Despawn();
        }
        public void Despawn()
        {
            if (IsSpent) return;
            IsSpent = true; gameObject.SetActive(false); Destroy(gameObject);
        }
    }
}
