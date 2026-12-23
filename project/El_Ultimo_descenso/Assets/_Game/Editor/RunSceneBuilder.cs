using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace ElUltimoDescenso.Editor
{
    public static class RunSceneBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/RunPrototype.unity";
        static Sprite square;
        static Material material;
        static EnemyController enemyPrefab;
        static EnemyController watcherPrefab, custodianPrefab, armoredPrefab, bindingPrefab;

        [MenuItem("El Último Descenso/Abrir juego")]
        public static void Open()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath)) EditorSceneManager.OpenScene(ScenePath);
            else Create();
        }
        public static void Create()
        {
            if (File.Exists(ScenePath)) { Debug.Log("El ciclo ya existe; no se sobrescribe."); return; }
            square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/Prototype/Square.png");
            material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Art/Prototype/Unlit.mat");
            enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/GuerreroErrante.prefab").GetComponent<EnemyController>();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera"; camera.orthographic = true; camera.orthographicSize = 7.8f;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.035f, .055f, .075f);
            camera.gameObject.AddComponent<AudioListener>();
            var player = ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Bjorn.prefab"))).GetComponent<PlayerController>();
            player.transform.position = new Vector2(-5, 0);
            CreateEnemyAssets();
            var rooms = new RoomController[16];
            for (int i = 0; i < rooms.Length; i++) rooms[i] = MakeRoom(i);
            var session = new GameObject("Ciclo de partida").AddComponent<RunSession>();
            Set(session, "player", player); Set(session, "rooms", rooms);
            var interfaceObject = new GameObject("Interfaz provisional");
            interfaceObject.AddComponent<UIDocument>().panelSettings = InterfaceSettings();
            var hud = interfaceObject.AddComponent<RunHud>(); Set(hud, "session", session);
            for (int i = 1; i < rooms.Length; i++) rooms[i].gameObject.SetActive(false);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] {
                new EditorBuildSettingsScene(ScenePath, true),
                new EditorBuildSettingsScene(PrototypeSceneBuilder.ScenePath, true)
            };
            UpgradeMainGame();
            AssetDatabase.SaveAssets();
            Debug.Log("RUN_PROTOTYPE_CREATED: " + ScenePath);
        }
        // Evolves the existing scene in place, preserving the original combat lab.
        public static void UpgradeMainGame()
        {
            square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/Prototype/Square.png");
            material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Art/Prototype/Unlit.mat");
            enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/GuerreroErrante.prefab").GetComponent<EnemyController>();
            CreateEnemyAssets();
            EditorSceneManager.OpenScene(ScenePath);
            var session = Object.FindAnyObjectByType<RunSession>();
            var rooms = new RoomController[16];
            for (int i = 0; i < Mathf.Min(session.Rooms.Count, rooms.Length); i++) rooms[i] = session.Rooms[i];
            for (int i = 4; i < rooms.Length; i++) if (rooms[i] == null) rooms[i] = MakeRoom(i);
            for (int i = 1; i <= 3; i++) Set(rooms[i], "displayName", $"Umbral de Hel · Sala {i}/3");
            Set(rooms[1], "enemyVariants", new[] { enemyPrefab });
            var source = new SerializedObject(rooms[2]).FindProperty("enemySpawns");
            var spawn = (Transform)source.GetArrayElementAtIndex(0).objectReferenceValue;
            for (int i = 1; i < source.arraySize; i++)
                Object.DestroyImmediate(((Transform)source.GetArrayElementAtIndex(i).objectReferenceValue).gameObject);
            spawn.localPosition = new Vector2(4, 0);
            Set(rooms[2], "enemySpawns", new[] { spawn }); Set(rooms[2], "enemyVariants", new[] { watcherPrefab });
            Set(rooms[3], "enemyVariants", new[] { enemyPrefab, watcherPrefab });
            Set(rooms[4], "enemyVariants", new[] { custodianPrefab });
            var exit = rooms[3].Doors[rooms[3].Doors.Count - 1];
            Set(exit, "destination", 4); Set(exit, "completesDescent", false);
            Set(rooms[5], "enemyVariants", new[] { armoredPrefab });
            Set(rooms[6], "enemyVariants", new[] { enemyPrefab, watcherPrefab });
            Set(rooms[7], "enemyVariants", new[] { armoredPrefab, watcherPrefab });
            var depthsExit = rooms[4].Doors[rooms[4].Doors.Count - 1];
            Set(depthsExit, "destination", 5); Set(depthsExit, "completesDescent", false);
            Set(rooms[9], "enemyVariants", new[] { bindingPrefab });
            var finalExit = rooms[7].Doors[rooms[7].Doors.Count - 1];
            Set(finalExit, "destination", 8); Set(finalExit, "completesDescent", false);
            for (int i = 4; i < rooms.Length; i++) rooms[i].gameObject.SetActive(false);
            ConfigureGeneratedRun(session, rooms);
            Set(session, "rooms", rooms);
            EditorSceneManager.MarkSceneDirty(session.gameObject.scene);
            EditorSceneManager.SaveScene(session.gameObject.scene, ScenePath);
            AssetDatabase.SaveAssets(); Debug.Log("VARIABLE_RUN_UPGRADED");
        }
        static void ConfigureGeneratedRun(RunSession session, RoomController[] rooms)
        {
            for (int i = 0; i < rooms.Length; i++)
            {
                var remove = new System.Collections.Generic.List<GameObject>();
                foreach (Transform child in rooms[i].transform)
                    if (child.GetComponent<RoomDoor>() != null || child.GetComponent<BoxCollider2D>() != null || child.GetComponent<SpikeTrap>() != null)
                        remove.Add(child.gameObject);
                foreach (var go in remove) Object.DestroyImmediate(go);
                var doors = new System.Collections.Generic.List<RoomDoor>();
                if (i == 0)
                {
                    Wall("Norte", rooms[i].transform, new Vector2(0, 5.25f), new Vector2(19, .5f));
                    Wall("Sur", rooms[i].transform, new Vector2(0, -5.25f), new Vector2(19, .5f));
                    SideWalls(rooms[i].transform, -1, false); SideWalls(rooms[i].transform, 1, true);
                    doors.Add(Portal(rooms[i], DoorSide.East, 1));
                }
                else
                {
                    SideWalls(rooms[i].transform, -1, true); SideWalls(rooms[i].transform, 1, true);
                    foreach (int vertical in new[] { -1, 1 })
                    {
                        foreach (int horizontal in new[] { -1, 1 }) Wall("Muro junto al portal", rooms[i].transform,
                            new Vector2(horizontal * 5.4f, vertical * 5.25f), new Vector2(8.2f, .5f));
                        var cap = new GameObject("Límite exterior del portal"); cap.transform.SetParent(rooms[i].transform, false);
                        cap.transform.localPosition = new Vector2(0, vertical * 5.9f); cap.AddComponent<BoxCollider2D>().size = new Vector2(2.6f, .2f);
                    }
                    foreach (DoorSide side in Enum.GetValues(typeof(DoorSide))) doors.Add(Portal(rooms[i], side, -1));
                }
                Set(rooms[i], "doors", doors.ToArray());
                Set(rooms[i], "storyFragment", i == 12 ? 1 : i == 4 ? 2 : i == 15 ? 3 : 0);
                if (i == 12 || i == 15)
                {
                    Set(rooms[i], "displayName", i == 12 ? "Refugio del Umbral" : "Refugio de las Profundidades");
                    Set(rooms[i], "memoryReward", 0); Set(rooms[i], "enemySpawns", Array.Empty<Transform>());
                    var loot = rooms[i].GetComponentInChildren<MemoryPickup>(true);
                    if (loot != null) Object.DestroyImmediate(loot.gameObject); Set(rooms[i], "memoryPickup", null);
                }
                else if (i == 4 || i == 9) Set(rooms[i], "memoryReward", i == 4 ? 50 : 75);
                else if (i >= 10) Set(rooms[i], "memoryReward", i <= 11 ? 20 : 25);
                if (i != 4 && i != 12 && i != 15)
                {
                    var heal = rooms[i].GetComponentInChildren<HealingPickup>(true);
                    if (heal != null) Object.DestroyImmediate(heal.gameObject); Set(rooms[i], "healingPickup", null);
                }
                if (i != 1 && i != 4 && i != 15)
                {
                    var altar = rooms[i].GetComponentInChildren<BlessingAltar>(true);
                    if (altar != null) Object.DestroyImmediate(altar.gameObject); Set(rooms[i], "blessingAltar", null);
                }
            }
            foreach (int index in new[] { 4, 12, 15 }) MakeHealing(rooms[index]);
            foreach (int index in new[] { 1, 4, 15 }) MakeBlessing(rooms[index]);
            rooms[1].GetComponentInChildren<BlessingAltar>(true).transform.localPosition = new Vector2(-5, 3.3f);
            var generator = session.GetComponent<RunGenerator>(); if (generator == null) generator = session.gameObject.AddComponent<RunGenerator>();
            Set(generator, "warrior", enemyPrefab); Set(generator, "watcher", watcherPrefab); Set(generator, "armored", armoredPrefab);
            Set(generator, "square", square); Set(generator, "material", material); Set(generator, "layouts", CreateLayouts());
            foreach (int index in RunPlan.UmbralCombats) { Set(rooms[index], "enemySpawns", Array.Empty<Transform>()); Set(rooms[index], "enemyVariants", Array.Empty<EnemyController>()); }
            foreach (int index in RunPlan.DepthsCombats) { Set(rooms[index], "enemySpawns", Array.Empty<Transform>()); Set(rooms[index], "enemyVariants", Array.Empty<EnemyController>()); }
        }
        static RoomDoor Portal(RoomController room, DoorSide side, int destination)
        {
            var door = Door(room, side == DoorSide.West ? -1 : 1, destination, false); Set(door, "side", (int)side);
            door.name = "Portal " + side;
            if (side == DoorSide.North || side == DoorSide.South)
            {
                door.transform.localPosition = new Vector2(0, side == DoorSide.North ? 5.25f : -5.25f);
                door.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            return door;
        }
        static RoomLayout[] CreateLayouts()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Game/Data")) AssetDatabase.CreateFolder("Assets/_Game", "Data");
            if (!AssetDatabase.IsValidFolder("Assets/_Game/Data/RoomLayouts")) AssetDatabase.CreateFolder("Assets/_Game/Data", "RoomLayouts");
            var result = new RoomLayout[12];
            string[] names = { "Patio partido", "Columnata", "Muros quebrados", "Dos bastiones", "Patio de esquinas", "Paso abierto",
                "Bastiones de Hel", "Columnas heladas", "Corredores rotos", "Piedras escalonadas", "Cruce de pinchos", "Pasos enfrentados" };
            RoomObstacle[][] obstacles = {
                new[] { O(-2.4f,2.2f,1.2f,1.8f), O(2.4f,-2.2f,1.2f,1.8f) },
                new[] { O(-2.8f,2.5f,1.1f,1.1f), O(2.8f,2.5f,1.1f,1.1f), O(-2.8f,-2.5f,1.1f,1.1f), O(2.8f,-2.5f,1.1f,1.1f) },
                new[] { O(-3,2,3,.6f), O(3,-2,3,.6f) },
                new[] { O(-2.8f,-2,1.6f,2.2f), O(2.8f,2,1.6f,2.2f) },
                new[] { O(-3.3f,2.8f,1.8f,.9f), O(3.3f,-2.8f,1.8f,.9f), O(-2,-1.8f,.7f,.7f), O(2,1.8f,.7f,.7f) },
                new[] { O(-2,2.8f,.8f,2.2f), O(2,-2.8f,.8f,2.2f) },
                new[] { O(-2.6f,1.8f,1.2f,1.6f), O(2.6f,-1.8f,1.2f,1.6f) },
                new[] { O(-2.8f,1.8f,1,1), O(2.8f,1.8f,1,1), O(-2.8f,-1.8f,1,1), O(2.8f,-1.8f,1,1) },
                new[] { O(-3,2,2,.6f), O(3,-2,2,.6f) },
                new[] { O(-2,2.7f,.9f,1.4f), O(2,-2.7f,.9f,1.4f) },
                new[] { O(-3,1.8f,1.2f,1.2f), O(3,1.8f,1.2f,1.2f), O(-3,-1.8f,1.2f,1.2f), O(3,-1.8f,1.2f,1.2f) },
                new[] { O(-2.5f,-2.3f,1.4f,2.2f), O(2.5f,2.3f,1.4f,2.2f) }
            };
            Vector2[][] traps = {
                new[] { V(-4,-2.8f), V(2.6f,3.5f) }, new[] { V(-4,3.4f), V(2,-3.5f) },
                new[] { V(-3,-3.4f), V(3,3.4f) }, new[] { V(-4,1.8f), V(4,-1.8f) },
                new[] { V(-1.8f,3.8f), V(1.8f,-3.8f) }, new[] { V(-4,3.5f), V(4,-3.5f) }
            };
            for (int i = 0; i < result.Length; i++)
            {
                string path = $"Assets/_Game/Data/RoomLayouts/Layout{i:00}.asset";
                var layout = AssetDatabase.LoadAssetAtPath<RoomLayout>(path);
                if (layout == null) { layout = ScriptableObject.CreateInstance<RoomLayout>(); AssetDatabase.CreateAsset(layout, path); }
                layout.title = names[i]; layout.region = i < 6 ? 1 : 2; layout.obstacles = obstacles[i];
                layout.spawnPoints = i % 2 == 0 ? new[] { V(5,2.8f), V(5,-2.8f), V(4,0) } : new[] { V(5,-2.8f), V(5,2.8f), V(-4,0) };
                layout.traps = i < 6 ? Array.Empty<Vector2>() : traps[i - 6]; EditorUtility.SetDirty(layout); result[i] = layout;
            }
            return result;
            RoomObstacle O(float x, float y, float width, float height) => new RoomObstacle(V(x,y), V(width,height));
            Vector2 V(float x, float y) => new Vector2(x,y);
        }
        static void CreateEnemyAssets()
        {
            const string projectilePath = "Assets/_Game/Prefabs/ProyectilEspectral.prefab";
            if (!File.Exists(projectilePath))
            {
                var go = new GameObject("Proyectil espectral");
                go.transform.localScale = new Vector3(.24f, .24f, 1);
                var sprite = go.AddComponent<SpriteRenderer>();
                sprite.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/Prototype/Circle.png");
                sprite.sharedMaterial = material; sprite.color = new Color(.25f, .9f, 1); sprite.sortingOrder = 15;
                go.AddComponent<EnemyProjectile>(); PrefabUtility.SaveAsPrefabAsset(go, projectilePath); Object.DestroyImmediate(go);
            }
            var projectile = AssetDatabase.LoadAssetAtPath<GameObject>(projectilePath).GetComponent<EnemyProjectile>();
            const string wavePath = "Assets/_Game/Prefabs/OleadaDelVinculo.prefab";
            if (!File.Exists(wavePath))
            {
                var wave = Object.Instantiate(projectile.gameObject); wave.name = "Oleada del vínculo";
                wave.GetComponent<SpriteRenderer>().color = new Color(.9f, .45f, .9f);
                var shot = wave.GetComponent<EnemyProjectile>(); Set(shot, "damage", 35); Set(shot, "speed", 7.15f); Set(shot, "lifetime", 1.82f);
                PrefabUtility.SaveAsPrefabAsset(wave, wavePath); Object.DestroyImmediate(wave);
            }
            bindingPrefab = EnemyAsset("GuardianDelVinculo", EnemyKind.BindingGuardian, 500, new Color(.85f, .4f, .65f),
                AssetDatabase.LoadAssetAtPath<GameObject>(wavePath).GetComponent<EnemyProjectile>());
            watcherPrefab = EnemyAsset("VigiaEspectral", EnemyKind.SpectralWatcher, 100, new Color(.3f, .7f, .95f), projectile);
            armoredPrefab = EnemyAsset("GuardianAcorazado", EnemyKind.ArmoredGuardian, 200, new Color(.7f, .52f, .3f), null);
            custodianPrefab = EnemyAsset("CustodioDelUmbral", EnemyKind.ThresholdCustodian, 300, new Color(.65f, .45f, .85f), null);
        }
        static EnemyController EnemyAsset(string name, EnemyKind kind, int hp, Color color, EnemyProjectile projectile)
        {
            string path = "Assets/_Game/Prefabs/" + name + ".prefab";
            if (!File.Exists(path))
            {
                var go = Object.Instantiate(enemyPrefab.gameObject); go.name = name;
                go.transform.localScale = (kind == EnemyKind.ThresholdCustodian || kind == EnemyKind.BindingGuardian) ? new Vector3(1.4f, 1.4f, 1) : Vector3.one;
                var sprite = go.GetComponent<SpriteRenderer>(); sprite.color = color;
                if (kind == EnemyKind.ThresholdCustodian || kind == EnemyKind.BindingGuardian || kind == EnemyKind.ArmoredGuardian) sprite.sprite = square;
                Set(go.GetComponent<Health>(), "maximum", hp);
                Set(go.GetComponent<Health>(), "hitProtection", .05f);
                var controller = go.GetComponent<EnemyController>();
                Set(controller, "kind", (int)kind); Set(controller, "projectilePrefab", projectile);
                Set(controller, "preparation", kind == EnemyKind.SpectralWatcher ? .39f : kind == EnemyKind.ThresholdCustodian ? .48f : kind == EnemyKind.ArmoredGuardian ? .42f : .46f);
                Set(controller, "recovery", kind == EnemyKind.SpectralWatcher ? .65f : 0f);
                Set(controller, "speed", kind == EnemyKind.SpectralWatcher ? 2f : 2.2f);
                if (kind == EnemyKind.ArmoredGuardian)
                {
                    Set(controller, "chargePreparation", 1f); Set(controller, "chargeSpeed", 8f);
                    Set(controller, "chargeDistance", 5f); Set(controller, "recovery", .9f);
                }
                if (kind == EnemyKind.BindingGuardian)
                {
                    Set(controller, "preparation", .42f);
                    Set(controller, "chargePreparation", .7f);
                    Set(controller, "wavePreparation", .58f);
                    Set(controller, "speed", 2.8f); Set(go.GetComponent<MeleeAttack>(), "arc", 140f);
                }
                if (kind == EnemyKind.ThresholdCustodian) Set(go.GetComponent<MeleeAttack>(), "arc", 360f);
                Set(go.GetComponent<MeleeAttack>(), "damage", (kind == EnemyKind.ThresholdCustodian || kind == EnemyKind.BindingGuardian) ? 40 : 25);
                Set(go.GetComponent<MeleeAttack>(), "reach", kind == EnemyKind.BindingGuardian ? 2.3f : kind == EnemyKind.ThresholdCustodian ? 2.1f : 1.45f);
                PrefabUtility.SaveAsPrefabAsset(go, path); Object.DestroyImmediate(go);
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<EnemyController>();
        }
        static PanelSettings InterfaceSettings()
        {
            const string path = "Assets/_Game/Art/Prototype/RunPanelSettings.asset";
            var settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
            if (settings != null) return settings;
            const string themePath = "Assets/_Game/Art/Prototype/RunTheme.tss";
            File.WriteAllText(themePath, "@import url(\"unity-theme://default\");\n");
            AssetDatabase.ImportAsset(themePath);
            settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(themePath);
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1280, 720);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight; settings.match = .5f;
            AssetDatabase.CreateAsset(settings, path); return settings;
        }
        public static void ConfigureInterface()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var hud = Object.FindAnyObjectByType<RunHud>();
            var document = hud.GetComponent<UIDocument>();
            if (document == null) document = hud.gameObject.AddComponent<UIDocument>();
            document.panelSettings = InterfaceSettings();
            EditorSceneManager.MarkSceneDirty(hud.gameObject.scene);
            EditorSceneManager.SaveScene(hud.gameObject.scene, ScenePath);
            AssetDatabase.SaveAssets(); Debug.Log("RUN_INTERFACE_CONFIGURED");
        }
        static RoomController MakeRoom(int index)
        {
            bool home = index == 0;
            string name = home ? "Valhalla" : index == 8 ? "La inscripción del vínculo" : index == 9 ? "Guardián del Vínculo" : index == 4 ? "Custodio del Umbral" : index >= 5 ? $"Profundidades de Hel · Sala {index - 4}/3" : $"Umbral de Hel · Sala {index}/3";
            var room = new GameObject(name).AddComponent<RoomController>();
            Set(room, "requiresNarrative", index == 8);
            Set(room, "displayName", name); Set(room, "isBase", home); Set(room, "memoryReward", index == 8 ? 0 : index == 9 ? 75 : index == 4 ? 50 : index >= 4 ? 25 : index == 3 ? 20 : 15);
            Set(room, "enemyPrefab", enemyPrefab);
            Visual("Suelo", room.transform, Vector2.zero, new Vector2(18, 10), home ? new Color(.25f, .19f, .12f) : index >= 5 ? new Color(.09f, .11f, .19f) : new Color(.10f + .015f * index, .17f, .20f));
            Wall("Norte", room.transform, new Vector2(0, 5.25f), new Vector2(19, .5f));
            Wall("Sur", room.transform, new Vector2(0, -5.25f), new Vector2(19, .5f));
            SideWalls(room.transform, -1, !home); SideWalls(room.transform, 1, index != 9);
            var doors = home || index == 9 ? new RoomDoor[1] : new RoomDoor[2];
            if (!home) doors[0] = Door(room, -1, index - 1, false);
            if (index != 9) doors[doors.Length - 1] = Door(room, 1, index + 1, false);
            Set(room, "doors", doors);
            var spawns = new Transform[home || index == 8 ? 0 : index == 1 || index == 4 || index == 5 || index == 9 ? 1 : 2];
            for (int i = 0; i < spawns.Length; i++)
            {
                var spawn = new GameObject("Aparición enemigo " + (i + 1)).transform; spawn.SetParent(room.transform);
                spawn.localPosition = spawns.Length == 1 ? new Vector2(4, 0) : new Vector2(3 + i, i == 0 ? 2.4f : -2.4f);
                spawns[i] = spawn;
            }
            Set(room, "enemySpawns", spawns);
            if (home)
            {
                var altar = Visual("Altar de mejoras", room.transform, new Vector2(-1, 0), new Vector2(1, 1), new Color(.9f, .65f, .25f));
                altar.AddComponent<UpgradeAltar>();
                Visual("Camino al descenso", room.transform, new Vector2(4, 0), new Vector2(5, 1.1f), new Color(.35f, .28f, .16f));
            }
            else
            {
                if (index == 1)
                {
                    Wall("Pilar izquierdo", room.transform, new Vector2(-2, 1.8f), new Vector2(1.2f, 2));
                    Wall("Pilar derecho", room.transform, new Vector2(2, -1.8f), new Vector2(1.2f, 2));
                    var altar = Visual("Bendición", room.transform, new Vector2(2.5f, 2.8f), new Vector2(.75f, .75f), new Color(.55f, .8f, 1));
                    var blessing = altar.AddComponent<BlessingAltar>(); Set(blessing, "owner", room);
                    Set(room, "blessingAltar", blessing); altar.SetActive(false);
                }
                else if (index < 4)
                {
                    Wall("Pilar superior", room.transform, new Vector2(index == 2 ? 0 : -2, 2), new Vector2(1.2f, 1.8f));
                    Wall("Pilar inferior", room.transform, new Vector2(index == 2 ? 0 : 2, -2), new Vector2(1.2f, 1.8f));
                }
                if (index == 6 || index == 7)
                {
                    MakeTrap(room, new Vector2(-1.5f, 1.8f));
                    MakeTrap(room, new Vector2(1.5f, -1.8f));
                }
                if (index == 8)
                {
                    var inscription = Visual("Inscripción del vínculo", room.transform, Vector2.zero, new Vector2(1.2f, 1.8f), new Color(.6f, .8f, .9f));
                    Set(inscription.AddComponent<NarrativeShrine>(), "owner", room);
                }
                if (index == 9)
                {
                    var seal = Visual("Sello del regreso", room.transform, new Vector2(5, 0), new Vector2(1.2f, 1.2f), new Color(1, .8f, .4f));
                    seal.transform.localRotation = Quaternion.Euler(0, 0, 45);
                    Set(seal.AddComponent<BindingSeal>(), "owner", room); seal.SetActive(false);
                }
                if (index != 8)
                {
                    var loot = Visual("Recuerdos", room.transform, Vector2.zero, new Vector2(.5f, .5f), new Color(1, .72f, .15f));
                    loot.transform.localRotation = Quaternion.Euler(0, 0, 45);
                    var pickup = loot.AddComponent<MemoryPickup>(); Set(pickup, "owner", room);
                    Set(room, "memoryPickup", pickup); loot.SetActive(false);
                }
            }
            return room;
        }
        static void MakeBlessing(RoomController room)
        {
            if (room.GetComponentInChildren<BlessingAltar>(true) != null) return;
            var altar = Visual("Bendición", room.transform, new Vector2(2.5f, 2.8f), new Vector2(.75f, .75f), new Color(.55f, .8f, 1));
            var blessing = altar.AddComponent<BlessingAltar>(); Set(blessing, "owner", room);
            Set(room, "blessingAltar", blessing); altar.SetActive(false);
        }
        static void MakeHealing(RoomController room)
        {
            if (room.GetComponentInChildren<HealingPickup>(true) != null) return;
            const string path = "Assets/_Game/Prefabs/Curacion.prefab";
            if (!File.Exists(path))
            {
                var root = new GameObject("Curación");
                Visual("Placa", root.transform, Vector2.zero, new Vector2(.9f, .9f), new Color(.06f, .2f, .13f));
                var horizontal = Visual("Cruz horizontal", root.transform, Vector2.zero, new Vector2(.65f, .19f), new Color(.3f, 1, .5f));
                var vertical = Visual("Cruz vertical", root.transform, Vector2.zero, new Vector2(.19f, .65f), new Color(.3f, 1, .5f));
                horizontal.GetComponent<SpriteRenderer>().sortingOrder = vertical.GetComponent<SpriteRenderer>().sortingOrder = 2;
                root.AddComponent<HealingPickup>();
                PrefabUtility.SaveAsPrefabAsset(root, path); Object.DestroyImmediate(root);
            }
            var pickup = ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path), room.transform)).GetComponent<HealingPickup>();
            pickup.transform.localPosition = new Vector2(-3, -2.5f);
            Set(pickup, "owner", room); Set(room, "healingPickup", pickup);
            pickup.gameObject.SetActive(false);
        }
        static void MakeTrap(RoomController room, Vector2 position)
        {
            var go = Visual("Pinchos · reposo / aviso / activos", room.transform, position,
                new Vector2(2.2f, 1.2f), new Color(.22f, .29f, .35f));
            go.AddComponent<SpikeTrap>();
            // Permanent markings make the hazard identifiable even while it is resting.
            for (int i = -1; i <= 1; i++)
            {
                var mark = Visual("Marca de pincho", go.transform, new Vector2(i * .27f, 0),
                    new Vector2(.13f, .25f), new Color(.7f, .78f, .8f));
                mark.transform.localRotation = Quaternion.Euler(0, 0, 45);
                mark.GetComponent<SpriteRenderer>().sortingOrder = 1;
            }
        }
        static void SideWalls(Transform parent, int side, bool opening)
        {
            if (!opening) { Wall("Muro lateral", parent, new Vector2(side * 9.25f, 0), new Vector2(.5f, 10)); return; }
            Wall("Muro junto a puerta", parent, new Vector2(side * 9.25f, 3.15f), new Vector2(.5f, 3.7f));
            Wall("Muro junto a puerta", parent, new Vector2(side * 9.25f, -3.15f), new Vector2(.5f, 3.7f));
            // Safety boundary beyond the portal; crossing its threshold changes rooms first.
            var cap = new GameObject("Límite exterior de puerta"); cap.transform.SetParent(parent);
            cap.transform.localPosition = new Vector2(side * 9.9f, 0);
            cap.AddComponent<BoxCollider2D>().size = new Vector2(.2f, 2.6f);
        }
        static RoomDoor Door(RoomController room, int side, int destination, bool completes)
        {
            var go = new GameObject(side > 0 ? "Puerta de salida" : "Puerta de entrada"); go.transform.SetParent(room.transform);
            go.transform.localPosition = new Vector2(side * 9.25f, 0);
            var barrier = go.AddComponent<BoxCollider2D>(); barrier.size = new Vector2(.5f, 2.6f);
            var panel = Visual("Estado de puerta", go.transform, Vector2.zero, new Vector2(.4f, 2.5f), new Color(.65f, .29f, .25f)).GetComponent<SpriteRenderer>();
            var door = go.AddComponent<RoomDoor>();
            Set(door, "owner", room); Set(door, "destination", destination); Set(door, "completesDescent", completes);
            Set(door, "barrier", barrier); Set(door, "panel", panel); door.SetOpen(room.IsBase);
            return door;
        }
        static GameObject Visual(string name, Transform parent, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name); go.transform.SetParent(parent); go.transform.localPosition = position; go.transform.localScale = size;
            var renderer = go.AddComponent<SpriteRenderer>(); renderer.sprite = square; renderer.sharedMaterial = material; renderer.color = color;
            renderer.sortingOrder = name == "Suelo" ? -10 : 0; return go;
        }
        static void Wall(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var go = Visual(name, parent, position, size, new Color(.3f, .39f, .42f)); go.AddComponent<BoxCollider2D>();
        }
        static void Set(Object target, string name, object value)
        {
            var serialized = new SerializedObject(target); var property = serialized.FindProperty(name);
            if (value is Array array)
            {
                property.arraySize = array.Length;
                for (int i = 0; i < array.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = (Object)array.GetValue(i);
            }
            else if (value is bool boolean) property.boolValue = boolean;
            else if (value is float number) property.floatValue = number;
            else if (value is int integer) property.intValue = integer;
            else if (value is string text) property.stringValue = text;
            else property.objectReferenceValue = (Object)value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        public static void BuildLinux()
        {
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { ScenePath, PrototypeSceneBuilder.ScenePath },
                locationPathName = "/tmp/ultimo-descenso-cycle/ElUltimoDescenso.x86_64",
                target = BuildTarget.StandaloneLinux64, options = BuildOptions.Development
            });
            if (result.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("Falló la compilación del ciclo de partida.");
            Debug.Log("RUN_PROTOTYPE_BUILD_SUCCEEDED");
        }
    }
}
