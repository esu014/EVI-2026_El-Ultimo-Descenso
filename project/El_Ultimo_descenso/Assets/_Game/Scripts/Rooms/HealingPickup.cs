using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class HealingPickup : MonoBehaviour
    {
        [SerializeField] RoomController owner;
        [SerializeField, Min(1)] int amount = 35;
        RunSession session;
        public int Amount => amount;
        public void Bind(RunSession value) => session = value;
        void Update()
        {
            if (session == null || session.Mode != RunMode.Playing) return;
            if (Vector2.Distance(transform.position, session.Player.transform.position) < .85f)
                session.CollectHealing(owner);
        }
    }
}
