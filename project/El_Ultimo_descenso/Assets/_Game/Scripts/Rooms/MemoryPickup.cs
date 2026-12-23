using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class MemoryPickup : MonoBehaviour
    {
        [SerializeField] RoomController owner;
        RunSession session;
        float nextTry;
        public void Bind(RunSession value) => session = value;
        void Update()
        {
            if (Time.unscaledTime < nextTry) return;
            if (session == null || session.Mode != RunMode.Playing || session.Player.GetComponent<Health>().IsDead) return;
            if (Vector2.Distance(transform.position, session.Player.transform.position) < .85f)
            {
                nextTry = Time.unscaledTime + 1;
                session.CollectMemories(owner);
            }
        }
    }
}
