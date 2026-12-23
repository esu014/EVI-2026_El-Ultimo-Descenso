using UnityEngine;

namespace ElUltimoDescenso
{
    [RequireComponent(typeof(Health), typeof(SpriteRenderer))]
    public sealed class ActorFeedback : MonoBehaviour
    {
        Health health;
        SpriteRenderer sprite;
        Color original;
        float flashUntil;
        int lastHealth;
        LineRenderer facing, healthBar;
        PlayerController player;
        SpriteRenderer artwork;
        float markerDistance;
        EnemyController enemy;
        // Only child renderers move. Targeting, colliders and warning sectors stay on the root.
        LimbRig limbs;
        MeleeAttack weapon;
        LineRenderer slash;
        SpriteRenderer shadow;
        readonly SpriteRenderer[] echoes = new SpriteRenderer[3];
        readonly Vector2[] echoPositions = new Vector2[3];
        readonly float[] echoTimes = new float[3];
        Vector2 previous, lastEcho;
        float stride, gait, fallAt = -1;
        int nextEcho;

        void CreateMotion()
        {
            weapon = GetComponent<MeleeAttack>();
            slash = PrototypeVisuals.NewLine("Estela del filo", transform, Color.white, .1f);
            slash.enabled = false;
            slash.positionCount = 17;
            slash.startWidth = .012f;
            slash.endWidth = .125f;
            if (player == null && (enemy == null || (!enemy.IsBoss && enemy.Kind != EnemyKind.ArmoredGuardian))) return;
            for (int i = 0; i < echoes.Length; i++)
            {
                var ghost = new GameObject("Rastro " + i).AddComponent<SpriteRenderer>();
                ghost.transform.SetParent(transform, false);
                ghost.sharedMaterial = artwork.sharedMaterial;
                ghost.sprite = artwork.sprite;
                ghost.sortingLayerID = artwork.sortingLayerID;
                ghost.sortingOrder = artwork.sortingOrder - 1;
                ghost.enabled = false;
                echoes[i] = ghost;
            }
        }

        void OnEnable()
        {
            limbs?.Reset();
            previous = lastEcho = transform.position;
            gait = stride = 0;
            fallAt = -1;
            if (slash != null) slash.enabled = false;
            foreach (var echo in echoes) if (echo != null) echo.enabled = false;
        }

        void Animate(Vector2 aim)
        {
            Vector2 here = transform.position;
            float distance = Vector2.Distance(here, previous);
            previous = here;
            bool jumped = distance > 1.6f;
            if (jumped) { gait = 0; lastEcho = here; }
            bool winding = enemy != null && enemy.State == EnemyController.Phase.Preparation;
            bool rushing = player != null ? player.IsDodging :
                enemy != null && enemy.State == EnemyController.Phase.Execution &&
                enemy.CurrentPattern == CustodianPattern.Charge;
            bool swinging = weapon != null && weapon.IsActive && !health.IsDead;
            bool spectral = enemy != null && (enemy.Kind == EnemyKind.SpectralWatcher || enemy.Kind == EnemyKind.BindingGuardian);
            if (Time.deltaTime > 0)
            {
                bool walking = distance > .001f && !jumped && !rushing && !health.IsDead;
                gait = Mathf.MoveTowards(gait, walking ? 1 : 0, Time.deltaTime * 10);
                if (walking) stride = Mathf.Repeat(stride + distance * 5.2f, Mathf.PI * 2);
            }
            float step = Mathf.Sin(stride) * gait;
            float turn = spectral ? 0 : step * 5;
            float lift = spectral ? .062f * Mathf.Sin(Time.time * 3.4f) : .035f * Mathf.Abs(step);
            Vector2 offset = Vector2.up * lift + Vector2.Perpendicular(aim) * (.04f * step);
            float scale = 1 + .012f * Mathf.Sin(Time.time * 3 + here.x) + .025f * Mathf.Abs(step);
            if (winding)
            {
                float pull = Mathf.SmoothStep(0,1,enemy.WindupProgress);
                offset -= aim * (.14f * pull);
                turn = enemy.CurrentPattern == CustodianPattern.FrontalStrike && !spectral ? -24 * pull : 0;
            }
            if (rushing) { offset = aim * .1f; turn = 0; }
            slash.enabled = swinging && GameFeedback.ImpactsEnabled;
            if (swinging)
            {
                aim = weapon.SwingDirection;
                float t = weapon.SwingProgress;
                turn = Mathf.Lerp(-15, 17, Mathf.SmoothStep(0,1,t));
                offset = aim * (.18f * Mathf.Sin(Mathf.PI * t));
                if (slash.enabled) DrawBlade(t);
            }
            if (GameFeedback.ImpactsEnabled && Time.time < flashUntil)
                offset -= aim * (.12f * Mathf.Sin(Mathf.PI * (flashUntil-Time.time) / .12f));
            if (health.IsDead)
            {
                if (fallAt < 0) fallAt = Time.time;
                float fall = Mathf.SmoothStep(0,1,(Time.time-fallAt)/.44f);
                turn = 52 * fall;
                offset = Vector2.down * (.12f * fall);
                scale = 1 - .25f * fall;
                artwork.color = Color.Lerp(Color.white, new Color(.32f,.36f,.42f,.48f),fall);
            }
            else fallAt = -1;
            artwork.transform.localPosition = offset;
            artwork.transform.localScale = new Vector3(scale,scale,1);
            artwork.transform.localRotation = Quaternion.Euler(0,0,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg + 90 + turn);
            limbs.Pose(step, winding ? enemy.WindupProgress : 0, swinging,
                swinging ? weapon.SwingProgress : 0, rushing, health.IsDead);
            shadow.color = new Color(.02f,.025f,.04f,health.IsDead ? .24f : .52f - lift);
            if (echoes[0] == null) return;
            if (!rushing) lastEcho = here;
            bool trails = GameFeedback.ImpactsEnabled && !jumped && !health.IsDead;
            if (trails && rushing && (here-lastEcho).sqrMagnitude >= .09f)
            {
                int i = nextEcho++ % echoes.Length;
                echoPositions[i] = lastEcho;
                echoes[i].transform.localRotation = artwork.transform.localRotation;
                echoTimes[i] = Time.time;
                echoes[i].enabled = true;
                lastEcho = here;
            }
            for (int i = 0; i < echoes.Length; i++)
            {
                var ghost = echoes[i];
                if (!ghost.enabled) continue;
                Vector2 relative = echoPositions[i] - here;
                var size = transform.lossyScale;
                ghost.transform.localPosition = new Vector3(relative.x / size.x, relative.y / size.y, 0);
                float alpha = .38f * (1 - (Time.time-echoTimes[i])/.14f);
                ghost.enabled = trails && alpha > 0;
                ghost.color = player != null ? new Color(.38f,.85f,1,alpha) : new Color(1,.5f,.22f,alpha);
            }
        }

        void DrawBlade(float t)
        {
            float end = Mathf.Min(1,t * 1.45f);
            float start = Mathf.Max(0,end - .62f);
            float heading = Mathf.Atan2(weapon.SwingDirection.y,weapon.SwingDirection.x);
            for (int i=0; i<17; i++)
            {
                float angle = heading + (Mathf.Lerp(start,end,i/16f)-.5f)*weapon.Arc*Mathf.Deg2Rad;
                slash.SetPosition(i,weapon.SwingOrigin + new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*weapon.Reach);
            }
            slash.startColor = new Color(1,.47f,.08f,0);
            slash.endColor = new Color(1,.92f,.65f,Mathf.Clamp01((1-t)*4));
        }


        void Awake()
        {
            health = GetComponent<Health>(); sprite = GetComponent<SpriteRenderer>(); original = sprite.color;
            player = GetComponent<PlayerController>(); enemy = GetComponent<EnemyController>();
            // Preserve the original renderer and gameplay geometry; the artwork is optional.
            var portrait = player != null ? NordicArt.Hero() :
                enemy != null ? NordicArt.Cell((int)enemy.Kind) : null;
            if (portrait != null)
            {
                markerDistance = (player != null ? 1.06f : .97f) * transform.lossyScale.x;
                var art = new GameObject(player != null ? "Arte de Björn" : "Arte de " + enemy.Kind);
                art.transform.SetParent(transform, false);
                artwork = art.AddComponent<SpriteRenderer>();
                artwork.sprite = portrait;
                artwork.sharedMaterial = sprite.sharedMaterial;
                artwork.sortingLayerID = sprite.sortingLayerID;
                artwork.sortingOrder = sprite.sortingOrder;
                // Ground the silhouette with a flattened copy of the original disc.
                shadow = new GameObject("Sombra").AddComponent<SpriteRenderer>();
                shadow.transform.SetParent(transform, false);
                shadow.transform.localPosition = new Vector3(0, -.09f, 0);
                shadow.transform.localScale = new Vector3(.9f, .68f, 1);
                shadow.sprite = sprite.sprite;
                shadow.sharedMaterial = sprite.sharedMaterial;
                shadow.sortingLayerID = sprite.sortingLayerID;
                shadow.sortingOrder = sprite.sortingOrder - 1;
                shadow.color = new Color(.02f, .025f, .04f, .55f);
                sprite.enabled = false;
                CreateMotion();
                limbs = new LimbRig(artwork, enemy?.Kind);
            }
            facing = PrototypeVisuals.NewLine("Orientación", transform, new Color(1, .95f, .7f), .08f);
            healthBar = PrototypeVisuals.NewLine("Salud", transform, original, .07f);
            lastHealth = health.Current; health.Changed += OnChanged;
            health.Damaged += OnDamage; health.Healed += OnHeal; health.DodgeAvoided += OnAvoid;
        }
        void OnChanged() { if (health.Current >= lastHealth) flashUntil = 0; lastHealth = health.Current; }
        void OnDamage(int amount) { flashUntil = Time.time + .12f; GameFeedback.Damage(health, amount); }
        void OnHeal(int amount) => GameFeedback.Healing(health, amount);
        void OnAvoid() => GameFeedback.Emit(FeedbackCue.Avoid, transform.position);
        void LateUpdate()
        {
            sprite.color = health.IsDead ? new Color(.25f, .28f, .3f) :
                GameFeedback.ImpactsEnabled && Time.time < flashUntil ? Color.white : health.IsInvulnerable ? new Color(.65f, .85f, 1) : enemy != null && enemy.IsSlowed ? new Color(.55f, .95f, 1) : original;
            Vector2 direction = player != null ? player.Aim : enemy != null ? enemy.Facing : Vector2.right;
            if (artwork != null)
            {
                artwork.color = health.IsDead ? new Color(.25f, .28f, .3f) :
                    GameFeedback.ImpactsEnabled && Time.time < flashUntil ? new Color(1, .38f, .32f) :
                    health.IsInvulnerable ? new Color(.65f, .85f, 1) :
                    enemy != null && enemy.IsSlowed ? new Color(.48f, .88f, 1) : Color.white;
                Animate(direction);
            }
            facing.enabled = healthBar.enabled = !health.IsDead;
            Vector2 origin = transform.position;
            float barHeight = artwork != null ? markerDistance + .15f : .65f;
            if (artwork != null)
            {
                // Keep the aim marker clear of the axe and shoulders.
                Vector2 tip = origin + direction * markerDistance;
                Vector2 side = Vector2.Perpendicular(direction) * .095f;
                Vector2 tail = tip - direction * .13f;
                facing.positionCount = 3;
                facing.SetPosition(0, tail + side);
                facing.SetPosition(1, tip);
                facing.SetPosition(2, tail - side);
            }
            else
            {
                facing.positionCount = 2;
                facing.SetPosition(0, origin + direction * .35f);
                facing.SetPosition(1, origin + direction * .65f);
            }
            healthBar.positionCount = 2;
            healthBar.SetPosition(0, origin + new Vector2(-.4f, barHeight));
            healthBar.SetPosition(1, origin + new Vector2(-.4f + .8f * health.Current / health.Maximum, barHeight));
        }
        void OnDestroy()
        {
            if (health == null) return;
            health.Changed -= OnChanged; health.Damaged -= OnDamage; health.Healed -= OnHeal; health.DodgeAvoided -= OnAvoid;
        }
    }
}
