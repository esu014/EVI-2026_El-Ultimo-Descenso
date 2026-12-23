using UnityEngine;

namespace ElUltimoDescenso
{
    public abstract class InteractionPoint : MonoBehaviour
    {
        public const float Radius = 1.8f;
        public abstract string Prompt { get; }
        public virtual bool IsAvailable => true;
        public abstract bool Interact(RunSession session);
    }
}
