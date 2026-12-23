using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class NarrativeShrine : InteractionPoint
    {
        [SerializeField] RoomController owner;
        void Awake()
        {
            var stone = Resources.Load<Texture2D>("Arte/Vinculo");
            if (stone == null || !TryGetComponent<SpriteRenderer>(out var view)) return;
            view.sprite = Sprite.Create(stone, new Rect(0,0,stone.width,stone.height),
                new Vector2(.5f,.5f), stone.height / 2.25f, 0, SpriteMeshType.FullRect);
            view.color = Color.white;
            transform.localScale = Vector3.one;
        }

        public RoomController Owner => owner;
        public override bool IsAvailable => owner != null && !owner.NarrativeAcknowledged;
        public override string Prompt => "E · Leer la inscripción del vínculo";
        public override bool Interact(RunSession session) => session.OpenNarrative(this);
    }
}
