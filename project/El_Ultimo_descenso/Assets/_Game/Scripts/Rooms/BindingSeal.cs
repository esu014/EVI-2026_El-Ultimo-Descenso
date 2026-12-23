using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class BindingSeal : InteractionPoint
    {
        [SerializeField] RoomController owner;
        void Awake()
        {
            var seal = Resources.Load<Texture2D>("Arte/Sello");
            if (seal == null || !TryGetComponent<SpriteRenderer>(out var view)) return;
            view.sprite = Sprite.Create(seal, new Rect(0, 0, seal.width, seal.height),
                new Vector2(.5f, .5f), seal.width / 1.75f, 0, SpriteMeshType.FullRect);
            view.color = Color.white;
            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;
        }

        public RoomController Owner => owner;
        public override bool IsAvailable => owner != null && owner.IsCleared && owner.LivingBoss == null;
        public override string Prompt => "E · Romper el sello y renunciar al regreso al Valhalla";
        public override bool Interact(RunSession session) => session.BreakSeal(this);
    }
}
