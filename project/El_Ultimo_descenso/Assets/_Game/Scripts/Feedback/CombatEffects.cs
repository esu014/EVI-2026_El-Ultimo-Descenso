using UnityEngine;
using UnityEngine.Rendering;

namespace ElUltimoDescenso
{
    public sealed partial class GameFeedback
    {
        struct Spark
        {
            public LineRenderer Line;
            public Vector2 Origin, Travel;
            public Color Tint;
            public float Start, Lifetime, Width;
            public bool Ash;
        }
        // Reuse a fixed budget even when one swing kills several enemies.
        readonly Spark[] sparks = new Spark[64];
        int cursor;
        float shakeUntil, strength;
        Vector3 renderOffset;
        Camera shakenCamera;

        void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += BeforeRender;
            RenderPipelineManager.endCameraRendering += AfterRender;
        }
        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= BeforeRender;
            RenderPipelineManager.endCameraRendering -= AfterRender;
            ClearParticles();
        }
        void BeforeRender(ScriptableRenderContext context, Camera cam)
        {
            if (paused || !settings.impacts || Time.time >= shakeUntil || shakenCamera != null || cam != Camera.main) return;
            float remaining = (shakeUntil - Time.time) / .16f;
            renderOffset = new Vector3(Mathf.Sin(remaining*15), Mathf.Cos(remaining*21)*.65f, 0)
                * (remaining * remaining * strength);
            shakenCamera = cam;
            cam.transform.position += renderOffset;
        }
        void AfterRender(ScriptableRenderContext context, Camera cam)
        {
            if (cam != null && cam == shakenCamera)
            {
                cam.transform.position -= renderOffset;
                shakenCamera = null;
            }
        }
        void ClearParticles()
        {
            shakeUntil = 0;
            AfterRender(default, shakenCamera);
            foreach (var s in sparks) if (s.Line != null) s.Line.enabled = false;
        }
        void Kick(float size)
        {
            if (Time.time >= shakeUntil || size >= strength)
            {
                shakeUntil = Time.time + .16f;
                strength = size;
            }
        }
        void Scatter(Vector2 origin, Color tint, int count, float reach, bool death)
        {
            for (int i = 0; i < count; i++)
            {
                int slot = cursor;
                cursor = (cursor+1) % sparks.Length;
                ref Spark s = ref sparks[slot];
                if (s.Line == null)
                {
                    s.Line = PrototypeVisuals.NewLine("Ascua", transform, Color.white, .04f);
                    s.Line.positionCount = 2;
                    s.Line.sortingOrder = 22;
                }
                float angle = (i + slot*.07f)*2.399963f;
                float variation = ((slot*37 + i*11)%23)/22f;
                s.Origin = origin;
                s.Travel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle))*reach*(.48f+.52f*variation);
                s.Start = Time.time;
                s.Ash = death && i%2 == 0;
                s.Lifetime = (s.Ash ? .65f : .19f) + variation*(death ? .29f : .11f);
                s.Width = s.Ash ? .095f : .058f;
                s.Tint = i%4 == 1 ? Color.Lerp(tint, Color.white, .54f) : tint;
                s.Line.SetPosition(0,origin);
                s.Line.SetPosition(1,origin);
                s.Line.enabled = true;
            }
        }
        void Impact(Health hp, EnemyController enemy, int amount)
        {
            if (!settings.impacts || paused) return;
            bool bossHit = enemy != null && enemy.IsBoss;
            bool lost = hp.IsDead;
            Color tint = hp.Faction == Faction.Player ? new Color(1,.22f,.08f) :
                enemy != null && enemy.Kind == EnemyKind.SpectralWatcher ? new Color(.15f,.87f,1) :
                bossHit && lost ? new Color(.86f,.36f,1) : new Color(1,.58f,.12f);
            Scatter(hp.transform.position, tint, lost ? (bossHit ? 42 : 22) : 9,
                lost ? (bossHit ? 2.45f : 1.6f) : .98f, lost);
            if (lost && bossHit) Kick(.115f);
            else if (amount >= 40) Kick(.065f);
        }
        void AnimateSparks()
        {
            foreach (var s in sparks)
            {
                if (s.Line == null || !s.Line.enabled) continue;
                float t = (Time.time-s.Start)/s.Lifetime;
                if (t >= 1) { s.Line.enabled = false; continue; }
                float fade = 1-t;
                Vector2 tip = s.Origin + s.Travel*(1-fade*fade);
                if (s.Ash) tip.y += t*t*.82f;
                Vector2 tail = s.Ash ? Vector2.up*.11f : s.Travel * Mathf.Min(t*1.6f, .32f*fade);
                s.Line.SetPosition(0,tip-tail);
                s.Line.SetPosition(1,tip);
                s.Line.startWidth = .006f;
                s.Line.endWidth = s.Width*fade;
                Color c = s.Tint;
                c.a = fade;
                s.Line.startColor = c;
                s.Line.endColor = Color.Lerp(c, new Color(1,1,.9f,fade), fade*.82f);
            }
        }

        // Separate from the audio rate limiter. The shock front never changes the damage area.
        internal static void Shock(Vector2 origin, float radius, Vector2 facing, int gap = 0)
        {
            var fx = instance;
            if (fx == null || fx.paused || !fx.settings.impacts) return;
            bool full = facing == Vector2.zero;
            fx.Kick(.055f);
            float heading = Mathf.Atan2(facing.y,facing.x)*Mathf.Rad2Deg;
            for (int layer=0; layer<2; layer++)
            {
                if (full) fx.Front(origin,radius,layer,0,360,true);
                else
                {
                    fx.Front(origin,radius,layer,heading-80,heading+gap-40,false);
                    fx.Front(origin,radius,layer,heading+gap+40,heading+80,false);
                }
            }
        }
        void Front(Vector2 origin,float radius,int layer,float from,float to,bool full)
        {
            if (to <= from) return;
            var r = rings[nextRing++ % VisualLimit];
            r.Active = r.Front = true;
            r.Burst = false;
            r.Position = origin;
            r.Started = Time.time;
            r.Radius = radius;
            r.Duration = .22f + layer*.10f;
            r.Color = layer == 0 ? new Color(1,.9f,.65f) :
                full ? new Color(.78f,.36f,1) : new Color(1,.2f,.48f);
            r.Line.loop = full;
            r.From = from;
            r.To = to;
            r.Width = layer == 0 ? .12f : .22f;
        }
        static void DrawFront(Ring r,float t)
        {
            int steps = r.Line.loop ? 64 : 24;
            r.Line.positionCount = steps;
            r.Line.widthMultiplier = 1;
            r.Line.startWidth = r.Line.endWidth = r.Width*(1-t);
            float radius = r.Radius*(1-.88f*(1-t)*(1-t));
            for (int i=0; i<steps; i++)
            {
                float a = Mathf.Lerp(r.From,r.To,i/(r.Line.loop ? 64f : 23f))*Mathf.Deg2Rad;
                r.Line.SetPosition(i,r.Position + new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius);
            }
        }
    }
}
