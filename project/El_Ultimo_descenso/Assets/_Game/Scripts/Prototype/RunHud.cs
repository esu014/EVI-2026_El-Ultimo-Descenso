using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ElUltimoDescenso
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class RunHud : MonoBehaviour
    {
        [SerializeField] RunSession session;
        VisualElement root, header, shade, dialog, landscape;
        readonly Dictionary<BlessingKind, VisualElement> activeBadges = new Dictionary<BlessingKind, VisualElement>();
        Font titleFont;
        Label axeStatus, location, stats, blessing, dodge, message, interaction, bossName, bossState;
        VisualElement bossPanel, footer, dodgeBox;
        ProgressBar playerHealth, bossHealth;
        VisualElement axeFill, dodgeFill;
        RouteView mini;
        VisualElement mapPanel;
        Label mapCaption;
        DescentMap shownMap;
        int shownRoom, shownMemories, shownDamage;
        RunMode displayedMode = (RunMode)(-1);
        Button buyButton, buyDamageButton;
        Label upgradeMessage, storyMessage, feedbackMessage, menuMessage;
        readonly List<Label> damageLabels = new List<Label>();
        static readonly Color Panel = new Color(.055f, .075f, .095f, .97f);
        static readonly Color Ink = new Color(.92f, .94f, .93f);

        void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            shownMap = null;
            shownRoom = shownMemories = shownDamage = -1;
            var bodyFont = Resources.Load<Font>("Almendra");
            if (bodyFont != null) root.style.unityFontDefinition = FontDefinition.FromFont(bodyFont);
            var theme = Resources.Load<StyleSheet>("Descent");
            if (theme != null && !root.styleSheets.Contains(theme)) root.styleSheets.Add(theme); root.pickingMode = PickingMode.Ignore;
            root.style.position = Position.Absolute;
            root.style.left = root.style.right = root.style.top = root.style.bottom = 0;
            root.style.color = Ink; root.style.fontSize = 16;
            header = HudBox(root, "bjorn-panel");
            header.style.left = 12; header.style.top = 10; header.style.width = 352;
            var shield = new VisualElement { pickingMode = PickingMode.Ignore };
            shield.style.position = Position.Absolute;
            shield.style.left = 10; shield.style.top = 7; shield.style.width = shield.style.height = 64;
            shield.generateVisualContent += SagaArt.Shield;
            header.Add(shield);
            location = Text(header, "", 18, true);
            location.style.marginLeft = 65; location.style.color = Gold;
            location.style.marginBottom = 2;
            playerHealth = Meter(header, "player-health");
            playerHealth.style.marginLeft = 65;
            var strip = new VisualElement { name = "blessing-strip" };
            strip.style.flexDirection = FlexDirection.Row;
            strip.style.alignItems = Align.Center;
            strip.style.marginTop = 8;
            strip.style.height = 24;
            header.Add(strip);
            stats = Text(strip, "", 15, true);
            stats.style.color = Gold;
            stats.style.marginBottom = 0;
            blessing = Text(strip, "", 15, true);
            blessing.style.marginLeft = 12;
            blessing.style.marginBottom = 0;
            activeBadges.Clear();
            foreach (var kind in BlessingCatalog.All)
            {
                var badge = Rune(kind);
                badge.name = "badge-" + kind;
                badge.style.backgroundColor = new Color(.13f,.19f,.22f);
                badge.style.marginLeft = 3;
                badge.style.display = DisplayStyle.None;
                strip.Add(badge);
                activeBadges.Add(kind, badge);
            }
            dodgeBox = HudBox(root, "skills-panel");
            dodgeBox.style.right = 12; dodgeBox.style.top = 10; dodgeBox.style.width = 222;
            axeStatus = Skill("axe", out axeFill);
            dodge = Skill("dodge", out dodgeFill);
            bossPanel = HudBox(root, "boss-panel");
            bossPanel.style.left = Length.Percent(50);
            bossPanel.style.marginLeft = -148;
            bossPanel.style.width = 296;
            bossPanel.style.top = 10;
            bossName = Text(bossPanel, "", 17, true); bossName.name = "boss-name";
            bossName.style.color = Gold;
            bossName.style.unityTextAlign = TextAnchor.MiddleCenter;
            bossName.style.marginBottom = 1;
            bossHealth = Meter(bossPanel, "boss-health");
            var notch = new VisualElement { pickingMode = PickingMode.Ignore };
            notch.style.position = Position.Absolute;
            notch.style.left = Length.Percent(50); notch.style.top = -1;
            notch.style.width = 2; notch.style.height = 6;
            notch.style.backgroundColor = Gold;
            bossHealth.Add(notch);
            bossState = Text(bossPanel, "", 15, true); bossState.name = "boss-state";
            bossState.style.marginTop = 3; bossState.style.marginBottom = 0;
            bossState.style.unityTextAlign = TextAnchor.MiddleCenter;
            footer = HudBox(root, "key-guide");
            footer.style.left = 12; footer.style.right = 12; footer.style.bottom = 9;
            footer.style.flexDirection = FlexDirection.Row;
            footer.style.justifyContent = Justify.Center;
            footer.style.flexWrap = Wrap.Wrap;
            foreach (var pair in new[] { ("WASD","Mover"), ("Ratón","Apuntar"), ("Clic izq.","Atacar"),
                ("Espacio","Esquivar"), ("E","Interactuar"), ("TAB","Mapa"), ("Esc","Pausa") })
            {
                var group = new VisualElement();
                group.style.flexDirection = FlexDirection.Row;
                group.style.marginLeft = group.style.marginRight = 7;
                var key = Text(group, pair.Item1, 14, true);
                key.style.color = Gold;
                key.style.marginRight = 5;
                key.style.marginBottom = 0;
                Text(group, pair.Item2, 14).style.marginBottom = 0;
                footer.Add(group);
            }
            message = Text(root, "", 16, true); message.style.position = Position.Absolute;
            message.style.left = 28; message.style.right = 28; message.style.bottom = 56;
            message.style.unityTextAlign = TextAnchor.MiddleCenter;
            message.style.color = Gold;
            message.style.unityTextOutlineWidth = .55f;
            message.style.unityTextOutlineColor = Color.black;
            root.UnregisterCallback<GeometryChangedEvent>(FitHud);
            root.RegisterCallback<GeometryChangedEvent>(FitHud);
            interaction = Text(root, ""); interaction.name = "interaction-prompt"; interaction.style.position = Position.Absolute;
            interaction.style.bottom = 112; interaction.style.left = Length.Percent(50);
            interaction.style.marginLeft = Length.Percent(-29); interaction.style.width = Length.Percent(58);
            interaction.style.paddingTop = 7; interaction.style.paddingBottom = 7;
            interaction.style.backgroundColor = Panel; interaction.style.unityTextAlign = TextAnchor.MiddleCenter;
            damageLabels.Clear();
            for (int i = 0; i < 16; i++)
            {
                var number = Text(root, "", 19, true); number.name = "impact-number-" + i;
                number.style.position = Position.Absolute; number.style.width = 110; number.style.height = 28;
                number.style.unityTextAlign = TextAnchor.MiddleCenter; number.style.display = DisplayStyle.None;
                damageLabels.Add(number);
            }
            mapPanel = HudBox(root, "map-panel");
            mapPanel.style.top = 112;
            mapPanel.style.right = 12;
            mapPanel.style.width = 222;
            mapPanel.style.paddingLeft = mapPanel.style.paddingRight = 5;
            mapPanel.style.paddingTop = mapPanel.style.paddingBottom = 4;
            mapPanel.style.display = DisplayStyle.None;
            mapCaption = Text(mapPanel, "", 13, true);
            mapCaption.style.marginLeft = 9;
            mapCaption.style.marginTop = 5;
            mapCaption.style.marginBottom = 3;
            mapCaption.style.color = new Color(1,.79f,.37f);
            mini = new RouteView(true);
            mapPanel.Add(mini);
            titleFont = Resources.Load<Font>("Metamorphous");
            BuildArrival();
            shade = new VisualElement { name = "modal-overlay" };
            shade.style.position = Position.Absolute; shade.style.left = shade.style.right = shade.style.top = shade.style.bottom = 0;
            shade.style.backgroundColor = new Color(0, 0, 0, .58f);
            shade.style.alignItems = Align.Center; shade.style.justifyContent = Justify.Center;
            root.Add(shade);
            landscape = new VisualElement { name = "hel-sky", pickingMode = PickingMode.Ignore };
            landscape.style.position = Position.Absolute;
            landscape.style.left = landscape.style.right = landscape.style.top = landscape.style.bottom = 0;
            landscape.style.backgroundColor = new Color(.035f,.09f,.14f);
            var fjord = Resources.Load<Texture2D>("Arte/Fiordo");
            if (fjord != null)
            {
                landscape.style.backgroundImage = new StyleBackground(fjord);
                landscape.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                landscape.style.unityBackgroundImageTintColor = new Color(.86f,.89f,.94f);
            }
            else landscape.generateVisualContent += DrawHel;
            shade.Add(landscape);
            // Bound the whole modal, including its buttons, rather than just story text.
            var modalScroll = new ScrollView(ScrollViewMode.Vertical) { name = "modal-scroll" };
            modalScroll.style.width = 620; modalScroll.style.maxWidth = Length.Percent(92);
            modalScroll.style.maxHeight = Length.Percent(94); modalScroll.style.flexShrink = 1;
            modalScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            modalScroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            shade.Add(modalScroll);
            dialog = Box(modalScroll); dialog.name = "modal-content"; dialog.pickingMode = PickingMode.Position;
            dialog.style.flexShrink = 0;
            dialog.generateVisualContent += SagaArt.Frame;
            dialog.style.paddingLeft = dialog.style.paddingRight = 28;
            dialog.style.paddingTop = dialog.style.paddingBottom = 24;
            guideSeen = false;
            displayedMode = (RunMode)(-1);
        }
        // Static landscape drawn behind the front-end only. UI Toolkit caches the mesh.
        static void DrawHel(MeshGenerationContext context)
        {
            var rect = context.visualElement.contentRect;
            float w = rect.width, h = rect.height;
            if (w <= 0 || h <= 0) return;
            var p = context.painter2D;
            void Disc(float x, float y, float radius, Color tint)
            {
                p.fillColor = tint;
                p.BeginPath();
                p.Arc(new Vector2(x, y), radius, Angle.Degrees(0), Angle.Degrees(360));
                p.Fill();
            }
            var random = new System.Random(87);
            for (int i = 0; i < 95; i++)
                Disc((float)random.NextDouble()*w, (float)random.NextDouble()*h*.56f,
                    i%7 == 0 ? 1.6f : .8f, new Color(.71f,.88f,.95f,.6f));
            float r = Mathf.Min(w*.069f,h*.12f);
            for (int i = 8; i > 0; i--)
                Disc(w*.145f,h*.29f,r*(1+i*.15f),new Color(.43f,.78f,.87f,.035f));
            Disc(w*.145f,h*.29f,r,new Color(.96f,.83f,.57f));
            void Ridge(Color tint, float baseline, float amplitude)
            {
                p.fillColor = tint;
                p.BeginPath();
                p.MoveTo(new Vector2(0,h));
                for (int i = 0; i <= 42; i++)
                {
                    float y = baseline + Mathf.Sin(i*.51f)*.07f - amplitude*(float)random.NextDouble();
                    p.LineTo(new Vector2(w*i/42f,h*y));
                }
                p.LineTo(new Vector2(w,h));
                p.ClosePath();
                p.Fill();
            }
            Ridge(new Color(.15f,.31f,.36f),.59f,.24f);
            Ridge(new Color(.085f,.2f,.25f),.67f,.18f);
            Ridge(new Color(.04f,.115f,.16f),.77f,.15f);
            Ridge(new Color(.02f,.055f,.085f),.88f,.1f);
            SagaArt.Pines(p,w,h);
        }

        static readonly Color Gold = new Color(1,.83f,.52f);

        static VisualElement HudBox(VisualElement parent, string name)
        {
            var panel = new VisualElement { pickingMode = PickingMode.Ignore };
            parent.Add(panel);
            panel.name = name;
            panel.AddToClassList("saga-panel");
            panel.generateVisualContent += SagaArt.Rivets;
            return panel;
        }

        static ProgressBar Meter(VisualElement parent, string name)
        {
            var meter = new ProgressBar { name = name, lowValue = 0, pickingMode = PickingMode.Ignore };
            meter.AddToClassList("saga-meter");
            parent.Add(meter);
            return meter;
        }

        Label Skill(string id, out VisualElement fill)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.height = 37;
            dodgeBox.Add(row);
            var icon = new VisualElement { name = id + "-icon", pickingMode = PickingMode.Ignore };
            icon.style.width = icon.style.height = 32;
            icon.style.marginRight = 9;
            icon.generateVisualContent += SagaArt.Weapon;
            row.Add(icon);
            var stack = new VisualElement();
            stack.style.flexGrow = 1;
            row.Add(stack);
            var status = Text(stack, "", 15, true);
            status.name = id + "-status";
            status.style.marginBottom = 2;
            var rail = new VisualElement();
            rail.style.backgroundColor = new Color(.17f,.23f,.26f);
            stack.Add(rail);
            fill = new VisualElement { name = id + "-fill" };
            fill.style.height = 5;
            rail.Add(fill);
            return status;
        }

        void FitHud(GeometryChangedEvent evt)
        {
            float width = evt.newRect.width;
            bossPanel.style.marginLeft = Mathf.Max(-148, 370 - width / 2);
            if (width < 910)
            {
                bossPanel.style.marginLeft = -148;
                bossPanel.style.top = 120;
            }
            else bossPanel.style.top = 10;
            message.style.bottom = width < 850 ? 80 : 56;
        }

        static VisualElement Box(VisualElement parent)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.style.backgroundColor = Panel;
            box.style.borderTopWidth = box.style.borderBottomWidth = box.style.borderLeftWidth = box.style.borderRightWidth = 1;
            var border = new Color(.28f, .36f, .38f);
            box.style.borderTopColor = box.style.borderBottomColor = box.style.borderLeftColor = box.style.borderRightColor = border;
            parent.Add(box); return box;
        }
        static Label Text(VisualElement parent, string text, int size = 16, bool bold = false)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.style.whiteSpace = WhiteSpace.Normal; label.style.fontSize = size;
            label.style.marginBottom = 5; label.style.color = Ink;
            if (bold) label.style.unityFontStyleAndWeight = FontStyle.Bold;
            parent.Add(label); return label;
        }
        Button Action(string name, string caption, System.Action callback)
        {
            var button = new Button(callback) { name = name, text = caption };
            button.AddToClassList("descent-action");
            button.generateVisualContent += SagaArt.Studs;
            button.style.minHeight = 51; button.style.flexShrink = 0; button.style.marginTop = 12;
            button.style.fontSize = 17; button.style.whiteSpace = WhiteSpace.Normal;
            dialog.Add(button); return button;
        }
        void StoryText(string content, int height = 260)
        {
            var scroll = new ScrollView { name = "story-scroll" }; scroll.style.height = height; scroll.style.maxHeight = height;
            scroll.style.flexShrink = 1; dialog.Add(scroll); Text(scroll, content, illustration != null ? 18 : 16);
        }
        void RefreshNotices()
        {
            if (menuMessage != null) menuMessage.text = session.Message != null && session.Message.StartsWith("No se pudo guardar") ? session.Message : "";
            if (feedbackMessage != null) feedbackMessage.text = session.Feedback.SettingsError;
            if (storyMessage != null) storyMessage.text = session.Message != null && session.Message.StartsWith("No se pudo guardar") ? session.Message : "";
        }
        float guideStart;
        bool guideSeen;
        void UpdateGuide()
        {
            if (session.Mode != RunMode.Playing)
            {
                if (session.IsFrontEnd) guideSeen = false;
                footer.style.display = DisplayStyle.None;
                return;
            }
            if (!guideSeen || displayedMode == RunMode.Paused || displayedMode == RunMode.Defeat)
            {
                guideStart = Time.time;
                guideSeen = true;
            }
            float opacity = 1 - Mathf.SmoothStep(0, 1, (Time.time - guideStart - 4f) / .5f);
            footer.style.opacity = opacity;
            footer.style.display = opacity > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void Update()
        {
            if (session == null || root == null) return;
            PresentHall();
            // Keep save errors live without updating the hidden combat HUD in menus.
            if (session.IsFrontEnd && displayedMode == session.Mode)
            {
                RefreshNotices();
                return;
            }
            bool mapping = session.Mode == RunMode.Playing && session.Plan != null;
            mapPanel.style.display = mapping ? DisplayStyle.Flex : DisplayStyle.None;
            if (shownMap != session.Map || shownRoom != session.CurrentRoomIndex)
            {
                shownMap = session.Map;
                shownRoom = session.CurrentRoomIndex;
                location.text = session.LocationLabel;
                if (shownMap != null)
                {
                    mini.Show(shownMap);
                    int region = RunPlan.RegionOf(session.CurrentRoomIndex);
                    mapCaption.text = (region == 1 ? "UMBRAL" : "PROFUNDIDADES") +
                        $"   {session.ClearedEncounters(region)}/5    ·    TAB";
                }
            }
            var progress = session.Progress;
            header.style.display = progress == null || session.IsFrontEnd ? DisplayStyle.None : DisplayStyle.Flex;
            UpdateGuide();
            dodgeBox.style.display = session.IsFrontEnd ? DisplayStyle.None : DisplayStyle.Flex;
            message.style.display = session.IsFrontEnd ? DisplayStyle.None : DisplayStyle.Flex;
            shade.style.backgroundColor = session.IsFrontEnd ? new Color(.025f, .035f, .055f, .98f) : new Color(0, 0, 0, .58f);
            if (progress != null && !session.IsFrontEnd)
            {
                var health = session.Player.GetComponent<Health>();
                if (playerHealth.value != health.Current || playerHealth.highValue != health.Maximum || string.IsNullOrEmpty(playerHealth.title))
                {
                    playerHealth.highValue = health.Maximum;
                    playerHealth.value = health.Current;
                    playerHealth.title = $"Salud   {health.Current} / {health.Maximum}";
                }
                playerHealth.EnableInClassList("wounded", health.Current * 4 <= health.Maximum);
                if (shownMemories != progress.Memories)
                {
                    shownMemories = progress.Memories;
                    stats.text = $"Recuerdos  {shownMemories}";
                }
                var axe = session.Player.GetComponent<MeleeAttack>();
                bool ready = axe.IsReady && !session.Player.IsDodging && !health.IsDead;
                axeStatus.text = health.IsDead ? "Hacha inactiva" : session.Player.IsDodging ? "Hacha · esquivando" :
                    ready ? "Hacha lista" : $"Hacha · {Mathf.Ceil(axe.CooldownRemaining * 10) / 10:0.0} s";
                axeFill.style.width = Length.Percent(session.Player.IsDodging ? 0 : 100 * axe.Recharge);
                axeFill.style.backgroundColor = ready ? new Color(1, .77f, .34f) : new Color(.49f, .68f, .76f);

                foreach (var pair in activeBadges)
                {
                    bool owned = session.HasBlessing(pair.Key);
                    pair.Value.style.display = owned ? DisplayStyle.Flex : DisplayStyle.None;
                }
                if (shownDamage != axe.Damage)
                {
                    shownDamage = axe.Damage;
                    blessing.text = $"Daño  {shownDamage}";
                }
                var player = session.Player;
                float recharge = player.IsDodging ? 0 : 1 - Mathf.Clamp01(player.DodgeCooldown / Mathf.Max(.001f, player.DodgeRecovery));
                dodgeFill.style.width = Length.Percent(100 * recharge);
                dodgeFill.style.backgroundColor = new Color(.49f,.85f,.95f);
                axeStatus.style.color = ready ? Gold : Ink;
                dodge.text = player.IsDodging ? "Esquiva en curso" : player.DodgeCooldown > 0 ?
                    $"Esquiva · {Mathf.Ceil(player.DodgeCooldown * 10) / 10:0.0} s" :
                    axe.IsActive ? "Esquiva · atacando" : "Esquiva disponible";
            }
            var boss = session.CurrentRoom.LivingBoss;
            bossPanel.style.display = boss == null || session.IsFrontEnd ? DisplayStyle.None : DisplayStyle.Flex;
            if (boss != null)
            {
                bossName.text = boss.IsEnraged ? (boss.Kind == EnemyKind.BindingGuardian ? "GUARDIÁN · FASE II" : "CUSTODIO · FASE II") :
                    boss.Kind == EnemyKind.BindingGuardian ? "GUARDIÁN DEL VÍNCULO" : "CUSTODIO DEL UMBRAL";
                bossState.style.color = boss.State == EnemyController.Phase.Preparation ? Gold : Ink;
                bossState.text = boss.State == EnemyController.Phase.Preparation ?
                    (boss.CurrentPattern == CustodianPattern.Wave ? "Oleada · busca el hueco verde" :
                    boss.CurrentPattern == CustodianPattern.Charge ? "Embestida · apártate de la línea" :
                    boss.Kind == EnemyKind.ThresholdCustodian ? "Onda · sal del círculo" : "Barrida · sal del arco") :
                    boss.State == EnemyController.Phase.Execution ? "Ataque en curso" :
                    boss.State == EnemyController.Phase.Recovery ? "Recuperando el aliento" : "Busca una posición";
                var health = boss.GetComponent<Health>();
                if (bossHealth.value != health.Current || bossHealth.highValue != health.Maximum)
                {
                    bossHealth.highValue = health.Maximum; bossHealth.value = health.Current;
                    bossHealth.title = $"{health.Current} / {health.Maximum}";
                }
            }
            message.text = session.Message ?? "";
            var point = session.Mode == RunMode.Playing ? session.NearestInteraction() : null;
            interaction.style.display = point == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (point != null) interaction.text = point.Prompt;
            UpdateImpactNumbers();
            if (displayedMode != session.Mode) RebuildDialog();
            RefreshNotices();
            if (session.Mode == RunMode.Upgrades)
            {
                buyButton?.SetEnabled(progress.CanBuyVitality);
                buyDamageButton?.SetEnabled(progress.CanBuyDamage);
                if (upgradeMessage != null) upgradeMessage.text = session.Message != null && session.Message.StartsWith("No se pudo guardar la compra") ? session.Message : "";
            }
        }
        void UpdateImpactNumbers()
        {
            var feedback = session.Feedback; var camera = Camera.main;
            for (int i = 0; i < damageLabels.Count; i++)
            {
                var label = damageLabels[i];
                if (feedback == null || camera == null || session.IsFrontEnd || i >= feedback.Popups.Count || !feedback.ShowImpacts)
                { label.style.display = DisplayStyle.None; continue; }
                var popup = feedback.Popups[i]; float t = Mathf.Clamp01((Time.time - popup.Started) / .65f);
                var point = camera.WorldToViewportPoint(popup.Position + Vector2.up * (.5f + .55f * t));
                label.style.display = point.z > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                label.text = popup.Text; label.style.color = popup.Color; label.style.opacity = 1 - t;
                label.style.left = point.x * root.resolvedStyle.width - 55;
                label.style.top = (1 - point.y) * root.resolvedStyle.height;
            }
        }
        static VisualElement Rune(BlessingKind kind)
        {
            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.style.width = 24;
            icon.style.height = 24;
            icon.generateVisualContent += context =>
            {
                var pen = context.painter2D;
                pen.lineWidth = 2;
                pen.strokeColor = kind == BlessingKind.Escarcha ? new Color(.4f,.9f,1) :
                    kind == BlessingKind.Vigor ? new Color(.5f,1,.65f) : new Color(1,.79f,.39f);
                pen.BeginPath();
                void Line(int x, int y, int endX, int endY)
                {
                    pen.MoveTo(new Vector2(x, y));
                    pen.LineTo(new Vector2(endX, endY));
                }
                switch (kind)
                {
                    case BlessingKind.Filo:
                        Line(5,19,19,5); Line(5,12,12,19); Line(12,5,19,5); Line(19,5,19,12); break;
                    case BlessingKind.Escarcha:
                        Line(12,3,12,21); Line(4,7,20,17); Line(4,17,20,7); break;
                    case BlessingKind.Paso:
                        Line(4,5,11,12); Line(11,12,4,19); Line(12,5,19,12); Line(19,12,12,19); break;
                    case BlessingKind.Vigor:
                        Line(12,3,12,21); Line(3,12,21,12); break;
                    case BlessingKind.Eco:
                        Line(4,12,12,4); Line(12,4,20,12); Line(4,12,12,20); Line(12,20,20,12); Line(9,12,15,12); break;
                }
                pen.Stroke();
            };
            return icon;
        }

        void ActiveBlessings()
        {
            var title = Text(dialog, "BENDICIONES ACTIVAS", 15, true);
            title.style.color = new Color(1, .79f, .39f);
            bool any = false;
            foreach (var kind in BlessingCatalog.All)
            {
                if (!session.HasBlessing(kind)) continue;
                any = true;
                var row = new VisualElement { name = "active-" + kind };
                row.style.flexDirection = FlexDirection.Row;
                row.Add(Rune(kind));
                var detail = Text(row, BlessingCatalog.Name(kind) + " · " + BlessingCatalog.Description(kind), 15);
                detail.style.flexShrink = 1;
                dialog.Add(row);
            }
            if (!any) Text(dialog, "Aún no has elegido ninguna.", 15);
        }

        VisualElement veil, arrival, illustration;
        Label challenge;
        int previousHall;
        float entered, opened;
        void BuildArrival()
        {
            previousHall = -1;
            entered = -10;
            veil = new VisualElement { name = "door-fade", pickingMode = PickingMode.Ignore };
            veil.style.position = Position.Absolute;
            veil.style.left = veil.style.top = veil.style.bottom = veil.style.right = 0;
            veil.style.backgroundColor = new Color(.015f,.027f,.045f,.8f);
            root.Add(veil);
            arrival = new VisualElement { name = "boss-arrival", pickingMode = PickingMode.Ignore };
            arrival.style.position = Position.Absolute;
            arrival.style.left = arrival.style.right = Length.Percent(31);
            arrival.style.backgroundColor = new Color(.025f,.043f,.07f,.94f);
            arrival.style.paddingTop = 6;
            arrival.style.paddingBottom = 3;
            arrival.generateVisualContent += SagaArt.Rivets;
            challenge = Text(arrival,"",19);
            challenge.style.color = new Color(1,.84f,.57f);
            challenge.style.unityTextAlign = TextAnchor.MiddleCenter;
            arrival.style.display = veil.style.display = DisplayStyle.None;
            root.Add(arrival);
        }
        void PresentHall()
        {
            if (illustration != null)
                illustration.style.opacity = Mathf.SmoothStep(0,1,(Time.unscaledTime-opened)/.34f);
            if (session.Mode != RunMode.Playing)
            {
                arrival.style.display = veil.style.display = DisplayStyle.None;
                if (session.IsFrontEnd) previousHall = -1;
                return;
            }
            if (previousHall != session.CurrentRoomIndex)
            {
                previousHall = session.CurrentRoomIndex;
                entered = Time.time;
                var foe = session.CurrentRoom.LivingBoss;
                if (foe != null)
                {
                    bool first = foe.Kind == EnemyKind.ThresholdCustodian;
                    challenge.text = first ? "«Tu lugar está entre los elegidos.»" : "«Si rompes el sello, no habrá regreso.»";
                }
            }
            float age = Time.time-entered;
            veil.style.display = age < .24f ? DisplayStyle.Flex : DisplayStyle.None;
            if (age < .24f) veil.style.opacity = Mathf.SmoothStep(1,0,age/.24f);
            bool show = age < 2.45f && session.CurrentRoom.LivingBoss != null;
            arrival.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            if (!show) return;
            float fade = Mathf.SmoothStep(0,1,age/.22f);
            arrival.style.top = 130 + 10*(1-fade);
            arrival.style.opacity = fade * Mathf.SmoothStep(1,0,(age-1.82f)/.63f);
        }
        static string Illustration(RunMode mode) => mode == RunMode.Introduction ? "Promesa" :
            mode == RunMode.Defeat ? "Caida" : mode == RunMode.Reunion ? "Encuentro" :
            mode == RunMode.Victory ? "Alba" : null;

        void SceneArt(string name)
        {
            illustration = new VisualElement { name = "saga-art", pickingMode = PickingMode.Ignore };
            illustration.style.height = session.Mode == RunMode.Introduction ? 126 : 144;
            illustration.style.flexShrink = 0;
            illustration.style.marginBottom = 14;
            illustration.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("Arte/" + name));
            illustration.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            illustration.style.borderBottomColor = new Color(.84f,.63f,.33f);
            illustration.style.borderBottomWidth = 2;
            opened = Time.unscaledTime;
            illustration.style.opacity = 0;
            dialog.Add(illustration);
        }

        void RebuildDialog()
        {
            displayedMode = session.Mode; buyButton = buyDamageButton = null; upgradeMessage = storyMessage = feedbackMessage = menuMessage = null; dialog.Clear(); illustration = null;
            shade.style.display = session.Mode == RunMode.Playing ? DisplayStyle.None : DisplayStyle.Flex;
            if (session.Mode == RunMode.Playing) return;
            string art = Illustration(session.Mode);
            landscape.style.display = session.IsFrontEnd || art != null ? DisplayStyle.Flex : DisplayStyle.None;
            var modal = root.Q<ScrollView>("modal-scroll");
            modal.style.width = session.Mode == RunMode.Map ? 1020 : art != null ? 728 : 620;
            dialog.style.backgroundColor = session.Mode == RunMode.Map ? new Color(.045f,.073f,.09f,1) : Panel;
            modal.scrollOffset = Vector2.zero;
            var progress = session.Progress;
            string caption = session.Mode == RunMode.Map ? "MAPA DEL DESCENSO" : session.Mode == RunMode.PlayMenu ? "JUGAR" : session.Mode == RunMode.Credits ? "CRÉDITOS" : session.Mode == RunMode.Splash ? "EL ÚLTIMO DESCENSO" : session.Mode == RunMode.MainMenu ? "EL ÚLTIMO DESCENSO" : session.Mode == RunMode.ConfirmNewGame ? "¿EMPEZAR DE NUEVO?" :
                session.Mode == RunMode.ConfirmMainMenu ? "¿VOLVER AL MENÚ PRINCIPAL?" : session.Mode == RunMode.ConfirmQuit ? "¿SALIR DEL JUEGO?" :
                session.Mode == RunMode.Controls ? "CONTROLES Y CÓMO JUGAR" : session.Mode == RunMode.Onboarding ? "ANTES DE DESCENDER" :
                session.Mode == RunMode.Defeat ? "BJÖRN HA CAÍDO" : session.Mode == RunMode.Upgrades ? "ALTAR DEL VALHALLA" :
                session.Mode == RunMode.Blessing ? "ELIGE UNA BENDICIÓN" : session.Mode == RunMode.ConfirmReturn ? "¿TERMINAR EL INTENTO?" :
                session.Mode == RunMode.StorageError ? "NO SE PUDO LEER EL PROGRESO" : session.Mode == RunMode.Narrative ? "LA INSCRIPCIÓN DEL VÍNCULO" :
                session.Mode == RunMode.FeedbackSettings ? "OPCIONES" : session.Mode == RunMode.Introduction ? "PRÓLOGO · LA SILLA VACÍA" : session.Mode == RunMode.Journal ? "DIARIO DE BJÖRN" :
                session.Mode == RunMode.Memory ? StoryCatalog.Title(session.PendingStoryFragment) :
                session.Mode == RunMode.Reunion ? "AL FIN, JUNTOS" : session.Mode == RunMode.Victory ? "EL DESCENSO HA TERMINADO" : "PAUSA";
            if (session.Mode == RunMode.MainMenu || session.Mode == RunMode.Splash)
            {
                var crest = new VisualElement { name = "longship", pickingMode = PickingMode.Ignore };
                crest.style.height = 86;
                crest.style.flexShrink = 0;
                crest.generateVisualContent += SagaArt.Crest;
                dialog.Add(crest);
            }
            if (art != null) SceneArt(art);
            var heading = Text(dialog, caption, 26, true); heading.style.marginBottom = 16;
            if (titleFont != null)
            {
                heading.style.unityFontDefinition = FontDefinition.FromFont(titleFont);
                heading.style.unityFontStyleAndWeight = FontStyle.Normal;
            }
            heading.style.color = new Color(1,.83f,.52f);
            heading.style.unityTextAlign = TextAnchor.MiddleCenter;
            dialog.style.borderTopColor = dialog.style.borderBottomColor = new Color(.82f,.62f,.34f);
            dialog.style.borderTopWidth = dialog.style.borderBottomWidth = 2;
            switch (session.Mode)
            {
                case RunMode.Splash:
                    heading.name = "splash-title"; heading.style.fontSize = 36;
                    heading.style.unityTextAlign = TextAnchor.MiddleCenter;
                    var tagline = Text(dialog, "Un viaje a Hel. Una promesa que perdura.", 18);
                    tagline.style.unityTextAlign = TextAnchor.MiddleCenter;
                    var hint = Text(dialog, "Pulsa cualquier tecla para continuar", 14); hint.name = "splash-hint";
                    hint.style.marginTop = 28; hint.style.unityTextAlign = TextAnchor.MiddleCenter;
                    break;
                case RunMode.MainMenu:
                    heading.style.fontSize = 37; heading.style.letterSpacing = 1;
                    Text(dialog, "Desciende a Hel para reunirte con Sigrid.", 18).style.unityTextAlign = TextAnchor.MiddleCenter;
                    Action("open-play-menu", "Jugar", session.OpenPlayMenu);
                    Action("open-feedback-settings", "Opciones", session.OpenFeedbackSettings);
                    Action("open-credits", "Créditos", session.OpenCredits);
                    Action("request-quit", "Salir", session.RequestQuit);
                    break;
                case RunMode.PlayMenu:
                    Text(dialog, session.CanContinue ? session.SavedSummary + "\nContinuar empieza en el Valhalla; el descenso a medias no se guarda." : "Comienza una nueva partida. El progreso permanente se guarda durante el juego.", 14);
                    if (progress.GameCompleted) Text(dialog, "Historia completada · Puedes repetir el descenso fuera del epílogo.", 14);
                    Action("new-game", "Nueva partida", () => session.RequestNewGame());
                    Action("continue-game", "Continuar", () => session.ContinueFromMenu()).SetEnabled(session.CanContinue);
                    Action("close-play-menu", "Volver al menú principal · Esc", session.ClosePlayMenu);
                    menuMessage = Text(dialog, "", 14);
                    break;
                case RunMode.Credits:
                    Text(dialog, "EL ÚLTIMO DESCENSO · v" + Application.version, 20, true);
                    Text(dialog, "Equipo de desarrollo", 18, true);
                    var team = Text(dialog, "Pablo Raga Riera\nEnrique Sopeña Urbano\nCarlos Cebellán Férriz\nIris María Lorente Cutanda", 20);
                    team.name = "credits-team"; team.style.marginTop = 12; team.style.marginBottom = 20;
                    Action("close-credits", "Volver al menú principal · Esc", session.CloseCredits);
                    break;
                case RunMode.ConfirmNewGame:
                    Text(dialog, session.SavedSummary);
                    Text(dialog, "Se sustituirá tu progreso: recuerdos, mejoras, fragmentos de historia y desenlace. El prólogo y la guía volverán a aparecer. Los ajustes de sonido se conservan.");
                    menuMessage = Text(dialog, "", 14);
                    Action("confirm-new-game", "Sí, empezar desde cero", () => session.ConfirmNewGame());
                    Action("cancel-new-game", "Cancelar y conservar mi partida", session.CancelNewGame);
                    break;
                case RunMode.ConfirmMainMenu:
                    Text(dialog, "El descenso actual terminará. Se perderán las bendiciones y los objetos sin recoger. Conservarás los recuerdos recogidos, las mejoras y la historia descubierta. Continuar empezará en el Valhalla.");
                    Action("confirm-main-menu", "Sí, volver al menú", session.ConfirmMainMenu);
                    Action("cancel-main-menu", "Cancelar y seguir en pausa", session.CancelMainMenu);
                    break;
                case RunMode.ConfirmQuit:
                    Text(dialog, "Se cerrará el juego. Los archivos de progreso se conservan.");
                    Action("confirm-quit", "Sí, salir", () => session.ConfirmQuit());
                    Action("cancel-quit", "Cancelar", session.CancelQuit);
                    break;
                case RunMode.Controls:
                    StoryText(PlayerGuide.Controls, 280);
                    Action("close-controls", session.ControlsBackLabel, session.CloseControls);
                    break;
                case RunMode.Onboarding:
                    StoryText(PlayerGuide.FirstSteps, 260);
                    Text(dialog, "Puedes volver a consultar esta ayuda en Controles, dentro de Opciones.", 14);
                    storyMessage = Text(dialog, "", 14);
                    Action("complete-guidance", "Entendido · Empezar a jugar · E", () => session.CompleteGuidance());
                    Action("onboarding-main-menu", "Volver al menú principal", session.RequestMainMenu);
                    break;
                case RunMode.Map:
                    var map = session.Map;
                    var routeHint = Text(dialog, map.Hint, 17, true);
                    routeHint.name = "route-hint";
                    routeHint.style.color = new Color(1, .79f, .37f);
                    var chart = new RouteView(false);
                    dialog.Add(chart);
                    chart.Show(map);
                    Text(dialog, "Anillo dorado · Estás aquí      Línea dorada · Ruta sugerida      Tope rojo · Acceso sellado", 14);
                    Text(dialog, "Aspas · Combate      Corona · Jefe      Rombo · Altar o inscripción      Cruz · Refugio", 14);
                    Text(dialog, "Punto turquesa · Bendición disponible      Punto dorado · Poción o recuerdos", 14);
                    var back = Action("close-map", "Volver · TAB o Esc", session.CloseMap);
                    back.style.color = new Color(.07f,.11f,.13f);
                    back.style.unityFontStyleAndWeight = FontStyle.Bold;
                    var discovered = Text(dialog, $"SALAS DESCUBIERTAS    /    Umbral {session.ClearedEncounters(1)}/5    ·    Profundidades {session.ClearedEncounters(2)}/5", 15, true);
                    discovered.style.marginTop = 14;
                    discovered.name = "discovered-rooms";
                    foreach (int id in map.Order)
                    {
                        var row = Text(dialog, map.RoomLine(id), 15, id == map.Current);
                        row.name = "room-" + id;
                        if (id == map.Current) row.style.color = new Color(1,.79f,.37f);
                        else if (map.Nodes[id].Pending) row.style.color = new Color(1,.62f,.5f);
                    }
                    break;
                case RunMode.Paused:
                    Text(dialog, "La partida está en pausa. Los recuerdos recogidos y las mejoras ya están guardados.");
                    ActiveBlessings();
                    if (session.Plan != null)
                    {
                        Text(dialog, session.Map.Hint, 15);
                        Action("open-map", "Ver mapa del descenso", session.OpenMap);
                    }
                    Action("resume", "Reanudar", session.Resume);
                    Action("open-journal", $"Diario · Fragmentos de historia {progress.StoryFragmentCount}/{StoryCatalog.All.Count}", session.OpenJournal);
                    Action("open-feedback-settings", "Opciones · Sonido y controles", session.OpenFeedbackSettings);
                    if (!session.CurrentRoom.IsBase) Action("request-return", "Terminar el intento y volver al Valhalla", session.RequestReturn);
                    Action("request-main-menu", "Volver al menú principal", session.RequestMainMenu);
                    break;
                case RunMode.Upgrades:
                    Text(dialog, $"Disponibles: {progress.Memories} recuerdos · Ambas mejoras se conservan al morir.");
                    string cost = progress.VitalityLevel >= ProgressService.MaximumLevel ? $"{progress.MaximumHealth} de salud · Nivel máximo alcanzado" :
                        $"De {progress.MaximumHealth} a {progress.MaximumHealth + 20} de salud · Coste: {progress.NextUpgradeCost} recuerdos";
                    Text(dialog, $"SALUD · Nivel {progress.VitalityLevel}/{ProgressService.MaximumLevel} · +20 por nivel\n{cost}");
                    buyButton = Action("buy-vitality", "Comprar mejora de salud", () => session.BuyVitality());
                    buyButton.SetEnabled(progress.CanBuyVitality);
                    string damageCost = progress.DamageLevel >= ProgressService.MaximumLevel ? $"{progress.WeaponDamage} de daño · Nivel máximo alcanzado" :
                        $"De {progress.WeaponDamage} a {progress.WeaponDamage + 5} de daño · Coste: {progress.NextDamageUpgradeCost} recuerdos";
                    var damageInfo = Text(dialog, $"HACHA · Nivel {progress.DamageLevel}/{ProgressService.MaximumLevel} · +5 por nivel\n{damageCost}");
                    damageInfo.style.marginTop = 16;
                    buyDamageButton = Action("buy-damage", "Comprar mejora de daño", () => session.BuyDamage());
                    buyDamageButton.SetEnabled(progress.CanBuyDamage);
                    upgradeMessage = Text(dialog, "", 14); upgradeMessage.style.marginTop = 12;
                    Action("close-upgrades", "Volver", session.Resume);
                    break;
                case RunMode.Blessing:
                    ActiveBlessings();
                    Text(dialog, "ELIGE UNA BENDICIÓN NUEVA", 15, true);
                    Text(dialog, "Si cierras el altar, conservarás estas opciones.", 14);
                    foreach (var kind in session.OfferedBlessings)
                    {
                        var choice = kind;
                        Action(BlessingCatalog.ButtonName(choice), BlessingCatalog.Name(choice) + "\n" + BlessingCatalog.Description(choice),
                            () => session.ChooseBlessing(choice)).style.height = 78;
                    }
                    Action("close-blessing", "Volver sin elegir todavía", session.Resume);
                    break;
                case RunMode.Defeat:
                    Text(dialog, $"La marca arde. Cuando abres los ojos, vuelves a oír los cuernos del Valhalla.\n\nConservas {progress.Memories} recuerdos y tus mejoras permanentes. Las bendiciones del intento se pierden.\nPulsa E o el botón para regresar.");
                    Action("return-after-defeat", "Regresar al Valhalla", session.ReturnAfterDefeat);
                    Action("defeat-main-menu", "Volver al menú principal", session.RequestMainMenu);
                    break;
                case RunMode.ConfirmReturn:
                    Text(dialog, "Perderás las bendiciones y los objetos que no hayas recogido. Los recuerdos recogidos y las mejoras permanentes se conservan.");
                    Action("confirm-return", "Sí, terminar el intento", session.ConfirmReturn);
                    Action("cancel-return", "Cancelar", session.CancelReturn);
                    break;
                case RunMode.FeedbackSettings:
                    var feedback = session.Feedback;
                    Text(dialog, "Ajusta música y efectos por separado. Los avisos de peligro siguen siendo visibles con el sonido silenciado.");
                    var music = new Slider("Música", 0, 1) { name = "music-volume", showInputField = false };
                    music.SetValueWithoutNotify(feedback.MusicVolume); music.style.marginTop = 20; dialog.Add(music);
                    var effects = new Slider("Efectos", 0, 1) { name = "effects-volume", showInputField = false };
                    effects.SetValueWithoutNotify(feedback.EffectsVolume); effects.style.marginTop = 20; dialog.Add(effects);
                    var impacts = new Toggle("Destellos, pulsos y cifras de impacto") { name = "impact-effects" };
                    impacts.SetValueWithoutNotify(feedback.ShowImpacts); impacts.style.marginTop = 20; dialog.Add(impacts);
                    music.RegisterValueChangedCallback(evt => feedback.ApplySettings(evt.newValue, feedback.EffectsVolume, feedback.ShowImpacts));
                    effects.RegisterValueChangedCallback(evt => feedback.ApplySettings(feedback.MusicVolume, evt.newValue, feedback.ShowImpacts));
                    impacts.RegisterValueChangedCallback(evt => feedback.ApplySettings(feedback.MusicVolume, feedback.EffectsVolume, evt.newValue));
                    feedbackMessage = Text(dialog, "", 14); feedbackMessage.style.marginTop = 12;
                    Action("preview-feedback", "Probar sonido de confirmación", () => GameFeedback.Emit(FeedbackCue.Ui, session.Player.transform.position));
                    Action("open-controls", "Controles y cómo jugar", session.OpenControls);
                    Action("close-feedback-settings", session.OptionsBackLabel, session.CloseFeedbackSettings);
                    break;
                case RunMode.Introduction:
                    StoryText(StoryCatalog.Introduction, 211);
                    storyMessage = Text(dialog, "", 14);
                    Action("continue-introduction", "Continuar · E", () => session.CompleteIntroduction());
                    Action("introduction-main-menu", "Volver al menú principal", session.RequestMainMenu);
                    break;
                case RunMode.Memory:
                    Text(dialog, progress.HasStoryFragment(session.PendingStoryFragment) ? "Fragmento ya conservado en el diario. No entrega moneda." : "Fragmento de historia · Se conserva entre intentos. No entrega moneda.", 14);
                    StoryText(StoryCatalog.Text(session.PendingStoryFragment));
                    storyMessage = Text(dialog, "", 14);
                    Action("acknowledge-memory", "Conservar y continuar · E", () => session.AcknowledgeMemory());
                    break;
                case RunMode.Journal:
                    StoryText(session.JournalText, 300);
                    Action("close-journal", "Volver a la pausa · Esc", session.CloseJournal);
                    break;
                case RunMode.Narrative:
                    StoryText(StoryCatalog.Binding);
                    storyMessage = Text(dialog, "", 14);
                    Action("acknowledge-narrative", "Comprender el vínculo y continuar · E", () => session.AcknowledgeNarrative());
                    break;
                case RunMode.Reunion:
                    StoryText(StoryCatalog.Reunion, 242);
                    Action("continue-ending", "Continuar · E", session.ShowVictory);
                    break;
                case RunMode.Victory:
                    Text(dialog, $"En el Valhalla, la silla de Björn queda vacía. En Hel, dos huellas se alejan del sello.\n\nEl desenlace, tus {progress.Memories} recuerdos y tus mejoras permanentes se conservan. Puedes cerrar el juego o iniciar otra partida fuera de la historia.");
                    Action("victory-main-menu", "Volver al menú principal", session.RequestMainMenu);
                    Action("play-again", "Iniciar otro descenso fuera de la historia", session.ReturnAfterVictory);
                    break;
                case RunMode.StorageError:
                    Text(dialog, session.Message);
                    Action("retry-storage", "Reintentar lectura", session.InitializeProgress);
                    Action("open-feedback-settings", "Opciones", session.OpenFeedbackSettings);
                    Action("request-quit", "Salir", session.RequestQuit);
                    break;
            }
            var safeFocus = dialog.Q<Button>("cancel-new-game") ?? dialog.Q<Button>("cancel-main-menu") ?? dialog.Q<Button>("cancel-quit");
            if (safeFocus != null) { safeFocus.Focus(); return; }
            var continueButton = dialog.Q<Button>("continue-game");
            if (continueButton != null && continueButton.enabledSelf) { continueButton.Focus(); return; }
            foreach (var button in dialog.Query<Button>().ToList())
                if (button.enabledSelf) { button.Focus(); break; }
        }
    }
}
