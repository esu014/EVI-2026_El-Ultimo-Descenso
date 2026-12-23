using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ElUltimoDescenso
{
    // Temporary HUD and restart controls for the combat test, not the final menu system.
    public sealed class CombatPrototype : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] Health enemy;
        bool paused;
        GUIStyle title, body, large;
        Camera worldCamera;
        void Awake() { GameFeedback.Ensure(gameObject); Time.timeScale = 1; worldCamera = Camera.main; }
        void Update()
        {
            if (worldCamera != null) worldCamera.orthographicSize = Mathf.Max(7.4f, 10f / worldCamera.aspect);
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.rKey.wasPressedThisFrame) Restart();
            if (keyboard.escapeKey.wasPressedThisFrame) { paused = !paused; Time.timeScale = paused ? 0 : 1; GetComponent<GameFeedback>().SetContext(paused ? RunMode.Paused : RunMode.Playing, false); }
        }
        void Restart() { Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
        void OnDestroy() => Time.timeScale = 1;
        void OnGUI()
        {
            if (player == null || enemy == null) return;
            if (title == null)
            {
                title = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
                body = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
                large = new GUIStyle(title) { fontSize = 30, alignment = TextAnchor.MiddleCenter };
            }
            // Keep the provisional HUD readable at different window sizes.
            float scale = Mathf.Clamp(Screen.width / 1280f, .7f, 1.5f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float width = Screen.width / scale, height = Screen.height / scale;
            var health = player.GetComponent<Health>();
            GUI.Box(new Rect(16, 12, 440, 116), GUIContent.none);
            GUI.Label(new Rect(30, 20, 420, 32), "EL ÚLTIMO DESCENSO · Prototipo", title);
            GUI.Label(new Rect(30, 58, 420, 26), $"Björn: {health.Current}/{health.Maximum}   ·   Errante: {enemy.Current}/{enemy.Maximum}", body);
            GUI.Label(new Rect(30, 86, 420, 28), player.IsDodging ? "Esquiva en curso" : player.DodgeCooldown > 0 ? $"Esquiva: {player.DodgeCooldown:0.0} s" : "Esquiva disponible", body);
            GUI.Box(new Rect(16, height - 66, width - 32, 50), GUIContent.none);
            GUI.Label(new Rect(30, height - 57, width - 60, 44), "WASD · Moverse     Ratón · Orientar     Clic izq. · Atacar     Espacio · Esquivar     R · Reiniciar     Esc · Pausa", body);
            if (health.IsDead || enemy.IsDead || paused)
            {
                float x = (width - 500) * .5f, y = (height - 160) * .5f;
                GUI.Box(new Rect(x, y, 500, 160), GUIContent.none);
                string message = health.IsDead ? "BJÖRN HA CAÍDO" : enemy.IsDead ? "SALA COMPLETADA" : "PAUSA";
                GUI.Label(new Rect(x + 12, y + 15, 476, 50), message, large);
                GUI.Label(new Rect(x + 28, y + 72, 450, 55), health.IsDead || enemy.IsDead ? "Pulsa R para repetir el combate." : "Pulsa Esc para continuar.", body);
            }
        }
    }
}
