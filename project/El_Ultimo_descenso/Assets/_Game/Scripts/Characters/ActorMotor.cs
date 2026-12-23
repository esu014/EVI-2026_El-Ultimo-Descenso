using UnityEngine;
using System.Collections.Generic;

namespace ElUltimoDescenso
{
    // Sweeps the actual collider before moving, including during a fast dodge.
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class ActorMotor : MonoBehaviour
    {
        const float Skin = .025f;
        readonly List<RaycastHit2D> hits = new List<RaycastHit2D>(24);
        Rigidbody2D body;
        Collider2D shape;
        Health health;
        ContactFilter2D filter;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<Collider2D>();
            health = GetComponent<Health>();
            filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(Physics2D.AllLayers);
        }

        public void Move(Vector2 displacement, bool passThroughActors = false, bool slideAlongWalls = true)
        {
            if (health != null && health.IsDead) return;
            Vector2 position = body.position;
            // A second sweep lets the actor slide along a wall instead of stopping diagonally.
            for (int step = 0; step < (slideAlongWalls ? 2 : 1) && displacement.sqrMagnitude > .000001f; step++)
            {
                float distance = displacement.magnitude;
                Vector2 direction = displacement / distance;
                int count = shape.Cast(direction, filter, hits, distance + Skin);
                float allowed = distance;
                Vector2 normal = Vector2.zero;
                for (int i = 0; i < count; i++)
                {
                    var other = hits[i].collider;
                    if (other.attachedRigidbody == body) continue;
                    var actor = other.GetComponentInParent<Health>();
                    if (actor != null && (passThroughActors || actor.IsDead)) continue;
                    // A dodge may finish inside another actor. Always allow separation.
                    if (actor != null && hits[i].distance <= Skin &&
                        Vector2.Dot(direction, position - (Vector2)actor.transform.position) >= 0) continue;
                    // A cast beginning in a wall reports a synthetic normal opposite the sweep.
                    // Permit an outward step, but never let the actor press deeper into the wall.
                    if (actor == null && hits[i].distance == 0 &&
                        Vector2.Dot(direction, position - other.ClosestPoint(position)) > 0) continue;
                    if (Vector2.Dot(direction, hits[i].normal) >= -.001f) continue;
                    float clearance = Mathf.Max(0, hits[i].distance - Skin);
                    if (clearance < allowed) { allowed = clearance; normal = hits[i].normal; }
                }
                position += direction * allowed;
                // Update immediately so the next cast starts at the resolved position.
                body.position = position;
                displacement = direction * (distance - allowed);
                if (normal == Vector2.zero) break;
                displacement -= normal * Vector2.Dot(displacement, normal);
            }
        }
    }
}
