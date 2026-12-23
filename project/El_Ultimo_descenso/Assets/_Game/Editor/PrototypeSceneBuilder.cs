using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ElUltimoDescenso.Editor
{
    public static class PrototypeSceneBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/CombatPrototype.unity";
        const string Root = "Assets/_Game/";
        static Sprite square, circle;
        static Material material;

        [MenuItem("El Último Descenso/Abrir sala de pruebas")]
        public static void Open()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!File.Exists(ScenePath)) Create();
            else EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Create()
        {
            if (File.Exists(ScenePath)) { Debug.Log("El prototipo ya existe; no se sobrescribe."); return; }
            Directory.CreateDirectory(Root + "Art/Prototype");
            Directory.CreateDirectory(Root + "Prefabs");
            Directory.CreateDirectory(Root + "Scenes");
            square = MakeSprite("Square", false); circle = MakeSprite("Circle", true);
            material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            AssetDatabase.CreateAsset(material, Root + "Art/Prototype/Unlit.mat");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera"; camera.orthographic = true; camera.orthographicSize = 7.4f;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.035f, .055f, .075f);
            camera.gameObject.AddComponent<AudioListener>();
            var room = new GameObject("Sala de pruebas").transform;
            var floor = Visual("Suelo", Vector2.zero, new Vector2(18, 10), new Color(.12f, .18f, .2f), square);
            floor.transform.SetParent(room); floor.GetComponent<SpriteRenderer>().sortingOrder = -10;
            Wall("Muro norte", new Vector2(0, 5.25f), new Vector2(19, .5f), room);
            Wall("Muro sur", new Vector2(0, -5.25f), new Vector2(19, .5f), room);
            Wall("Muro oeste", new Vector2(-9.25f, 0), new Vector2(.5f, 10), room);
            Wall("Muro este", new Vector2(9.25f, 0), new Vector2(.5f, 10), room);
            Wall("Pilar izquierdo", new Vector2(-2, 1.8f), new Vector2(1.2f, 2), room);
            Wall("Pilar derecho", new Vector2(2, -1.8f), new Vector2(1.2f, 2), room);
            var player = Actor("Björn", new Color(.95f, .7f, .28f), false);
            var enemy = Actor("Guerrero errante", new Color(.76f, .34f, .35f), true);
            var playerAsset = PrefabUtility.SaveAsPrefabAsset(player, Root + "Prefabs/Bjorn.prefab");
            var enemyAsset = PrefabUtility.SaveAsPrefabAsset(enemy, Root + "Prefabs/GuerreroErrante.prefab");
            Object.DestroyImmediate(player); Object.DestroyImmediate(enemy);
            player = (GameObject)PrefabUtility.InstantiatePrefab(playerAsset);
            enemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyAsset);
            player.transform.position = new Vector2(-5, 0); enemy.transform.position = new Vector2(5, 0);
            Set(enemy.GetComponent<EnemyController>(), "target", player.GetComponent<Health>());
            var session = new GameObject("Sesión de prueba").AddComponent<CombatPrototype>();
            Set(session, "player", player.GetComponent<PlayerController>()); Set(session, "enemy", enemy.GetComponent<Health>());
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("COMBAT_PROTOTYPE_CREATED: " + ScenePath);
        }
        static GameObject Visual(string name, Vector2 position, Vector2 size, Color color, Sprite sprite)
        {
            var go = new GameObject(name); go.transform.position = position; go.transform.localScale = size;
            var renderer = go.AddComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.color = color; renderer.sharedMaterial = material;
            return go;
        }
        static void Wall(string name, Vector2 position, Vector2 size, Transform parent)
        {
            var wall = Visual(name, position, size, new Color(.3f, .39f, .42f), square);
            wall.transform.SetParent(parent); wall.AddComponent<BoxCollider2D>();
        }
        static GameObject Actor(string name, Color color, bool isEnemy)
        {
            var actor = Visual(name, Vector2.zero, Vector2.one, color, circle);
            actor.GetComponent<SpriteRenderer>().sortingOrder = 5;
            var body = actor.AddComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0; body.freezeRotation = true; body.interpolation = RigidbodyInterpolation2D.Interpolate;
            actor.AddComponent<CircleCollider2D>().radius = .38f;
            var health = actor.AddComponent<Health>();
            Set(health, "faction", isEnemy ? 1 : 0); Set(health, "maximum", isEnemy ? 125 : 100);
            Set(health, "hitProtection", isEnemy ? .05f : .45f);
            actor.AddComponent<ActorMotor>();
            var attack = actor.AddComponent<MeleeAttack>();
            Set(attack, "damage", isEnemy ? 30 : 25);
            Set(attack, "reach", isEnemy ? 1.45f : 1.65f);
            Set(attack, "arc", isEnemy ? 90f : 110f);
            Set(attack, "color", isEnemy ? new Color(1, .3f, .25f) : new Color(1, .85f, .4f));
            if (isEnemy) Set(actor.AddComponent<EnemyController>(), "recovery", .55f);
            else
            {
                Set(attack, "recovery", .5f);
                actor.AddComponent<PlayerController>();
            }
            actor.AddComponent<ActorFeedback>();
            return actor;
        }
        static Sprite MakeSprite(string name, bool round)
        {
            const int size = 64;
            var texture = new Texture2D(size, size);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
                pixels[y * size + x] = !round || Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(32, 32)) <= 31 ? Color.white : Color.clear;
            texture.SetPixels(pixels); texture.Apply();
            string path = Root + "Art/Prototype/" + name + ".png";
            File.WriteAllBytes(path, texture.EncodeToPNG()); Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite; importer.spritePixelsPerUnit = size;
            importer.mipmapEnabled = false; importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        static void Set(Object target, string name, object value)
        {
            var serialized = new SerializedObject(target); var field = serialized.FindProperty(name);
            if (value is int integer) field.intValue = integer;
            else if (value is float number) field.floatValue = number;
            else if (value is Color color) field.colorValue = color;
            else field.objectReferenceValue = (Object)value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        public static void VerifyAndBuild() { CapturePreview(); BuildLinux(); }

        public static void CapturePreview()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var camera = Camera.main;
            camera.orthographicSize = 7.4f;
            var target = new RenderTexture(1280, 720, 24);
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
            File.WriteAllBytes("/tmp/ultimo-descenso-preview.png", image.EncodeToPNG());
            camera.targetTexture = null; RenderTexture.active = null;
            Object.DestroyImmediate(image); Object.DestroyImmediate(target);
            Debug.Log("COMBAT_PROTOTYPE_PREVIEW_CAPTURED");
        }
        public static void BuildLinux()
        {
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath }, locationPathName = "/tmp/ultimo-descenso-prototype/ElUltimoDescenso.x86_64",
                target = BuildTarget.StandaloneLinux64, options = BuildOptions.Development
            });
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.Exception("No se pudo generar el ejecutable: " + report.summary.result);
            Debug.Log("COMBAT_PROTOTYPE_BUILD_SUCCEEDED");
        }
    }
}
