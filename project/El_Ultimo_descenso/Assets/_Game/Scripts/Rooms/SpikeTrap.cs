using UnityEngine;

namespace ElUltimoDescenso
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpikeTrap : MonoBehaviour
    {
        public enum Phase { Rest, Warning, Active, Disarmed }
        [SerializeField, Min(.1f)] float restDuration = 2;
        [SerializeField, Min(.1f)] float warningDuration = 1;
        [SerializeField, Min(.1f)] float activeDuration = .7f;
        [SerializeField, Min(1)] int damage = 20;
        RoomController owner;
        Health player;
        SpriteRenderer visual;
        LineRenderer rim;
        float remaining;
        readonly System.Collections.Generic.List<Collider2D> contacts = new System.Collections.Generic.List<Collider2D>(8);
        bool hitThisCycle;
        public Phase State { get; private set; }

        void Awake() => visual = GetComponent<SpriteRenderer>();
        void OnEnable() => Restart();
        // Returning to a room always starts with a full safe interval.
        public void Bind(RoomController room, Health target)
        {
            owner = room; player = target;
            if (owner != null && owner.IsCleared) Disarm(); else Restart();
        }
        void Restart() { hitThisCycle = false; SetPhase(Phase.Rest, restDuration); }
        public void Disarm() => SetPhase(Phase.Disarmed, 0);
        void SetPhase(Phase phase, float duration)
        {
            State = phase; remaining = duration;
            if (phase == Phase.Warning || phase == Phase.Active)
                GameFeedback.Emit(phase == Phase.Warning ? FeedbackCue.TrapWarning : FeedbackCue.TrapActive, transform.position);
            if (visual == null) visual = GetComponent<SpriteRenderer>();
            var plate = RoomArt.Surface(phase == Phase.Active ? RoomArt.Tile.Spikes : RoomArt.Tile.Rest);
            if (plate != null)
            {
                if (visual.transform == transform)
                {
                    var layer = new GameObject("Placa de pinchos").AddComponent<SpriteRenderer>();
                    layer.transform.SetParent(transform, false);
                    layer.sharedMaterial = visual.sharedMaterial;
                    layer.sortingOrder = visual.sortingOrder;
                    visual.enabled = false;
                    visual = layer;
                    rim = PrototypeVisuals.NewLine("Aviso de pinchos", transform, Color.white, .055f);
                    rim.sortingOrder = 2;
                    rim.useWorldSpace = false;
                    rim.loop = true;
                    rim.positionCount = 4;
                    rim.SetPositions(new[] { new Vector3(-.5f,-.5f), new Vector3(.5f,-.5f),
                        new Vector3(.5f,.5f), new Vector3(-.5f,.5f) });
                }
                rim.enabled = phase == Phase.Warning || phase == Phase.Active;
                rim.startColor = rim.endColor = new Color(1, .12f, .05f);
                visual.sprite = plate;
                visual.transform.localScale = new Vector3(1, 1 / plate.bounds.size.y, 1);
                visual.color = phase == Phase.Disarmed ? new Color(.38f, .43f, .47f) : Color.white;
                if (phase == Phase.Warning) Pulse();
                return;
            }
            visual.color = phase == Phase.Active ? new Color(1, .2f, .18f) :
                phase == Phase.Warning ? new Color(1, .7f, .15f) :
                phase == Phase.Disarmed ? new Color(.15f, .21f, .25f) : new Color(.28f, .36f, .43f);
        }
        void Pulse()
        {
            float pulse = .65f + .35f * Mathf.Cos(remaining * 4 * Mathf.PI);
            if (rim != null) rim.startColor = rim.endColor = Color.Lerp(new Color(1, .35f, .04f), new Color(1, .85f, .18f), pulse);
            visual.color = Color.Lerp(Color.white, new Color(1, .58f, .12f), pulse);
        }
        void FixedUpdate() => Step(Time.fixedDeltaTime);
        internal void Step(float deltaTime)
        {
            if (State == Phase.Disarmed || deltaTime <= 0 || player == null || player.IsDead) return;
            if (owner != null && owner.IsCleared) { Disarm(); return; }
            remaining -= deltaTime;
            if (State == Phase.Warning) Pulse();
            // At most one transition per physics step: a hitch cannot skip the visible warning.
            if (remaining <= 0)
            {
                if (State == Phase.Rest) SetPhase(Phase.Warning, warningDuration);
                else if (State == Phase.Warning) { hitThisCycle = false; SetPhase(Phase.Active, activeDuration); }
                else Restart();
            }
            if (State != Phase.Active || hitThisCycle) return;
            Vector2 size = new Vector2(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y));
            Physics2D.OverlapBox(transform.position, size, transform.eulerAngles.z, RoomNavigation.SolidFilter, contacts);
            foreach (var collider in contacts)
                if (collider.GetComponentInParent<Health>() == player)
                {
                    // One impact attempt per active interval, including a successful dodge.
                    player.TakeDamage(damage); hitThisCycle = true; break;
                }
        }
    }
}
