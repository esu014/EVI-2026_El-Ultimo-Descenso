using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class RoomDoor : InteractionPoint
    {
        [SerializeField] RoomController owner;
        [SerializeField] DoorSide side;
        RoomController target;
        RoomController[] requirements;
        public DoorSide Side => side;
        public Vector2 Outward => side == DoorSide.West ? Vector2.left : side == DoorSide.East ? Vector2.right : side == DoorSide.North ? Vector2.up : Vector2.down;
        public int RemainingRequirements
        {
            get { int count = 0; if (requirements != null) foreach (var room in requirements) if (!room.IsCleared) count++; return count; }
        }
        public RoomController[] Requirements => requirements ?? System.Array.Empty<RoomController>();
        public override bool IsAvailable => destination >= 0;
        public void Connect(int id, RoomController room, RoomController[] required)
        {
            destination = id; target = room; requirements = required;
        }
        [SerializeField] int destination;
        [SerializeField] bool completesDescent;
        [SerializeField] BoxCollider2D barrier;
        [SerializeField] SpriteRenderer panel;
        public RoomController Owner => owner;
        public int Destination => destination;
        public bool CompletesDescent => completesDescent;
        public bool IsOpen { get; private set; }
        public override string Prompt => RemainingRequirements > 0 ? $"Acceso sellado · Completa {RemainingRequirements} encuentro(s) pendiente(s) de la región" : !IsOpen ? (owner.RequiresNarrative && !owner.NarrativeAcknowledged ? "Puerta sellada · lee la inscripción" : "Puerta cerrada · derrota a todos los enemigos") :
            completesDescent ? "E · Terminar el recorrido y regresar al Valhalla" :
            destination == 0 ? "E · Volver al Valhalla (terminar el intento)" :
            owner.IsBase ? "E · Iniciar el descenso" : target != null ? "E · Ir a " + target.DisplayName + (target.IsCleared ? " · Superada" : "") : "E · Cruzar la puerta";
        SpriteRenderer gate;
        void DrawGate()
        {
            var wood = RoomArt.Surface(RoomArt.Tile.Gate);
            if (wood == null) return;
            if (gate == null)
            {
                gate = new GameObject("Umbral rúnico").AddComponent<SpriteRenderer>();
                gate.transform.SetParent(transform, false);
                gate.transform.localRotation = Quaternion.Euler(0, 0, 90);
                gate.sharedMaterial = panel.sharedMaterial;
                gate.sortingOrder = panel.sortingOrder + 1;
            }
            panel.enabled = false;
            gate.sprite = destination < 0 || IsOpen ? RoomArt.Surface(RoomArt.Tile.Masonry) : wood;
            gate.drawMode = destination < 0 || IsOpen ? SpriteDrawMode.Tiled : SpriteDrawMode.Simple;
            float depth = IsOpen ? .13f : destination < 0 ? .5f : .59f;
            float unit = depth / gate.sprite.bounds.size.y;
            gate.transform.localScale = new Vector3(gate.drawMode == SpriteDrawMode.Simple ? 2.5f : unit, unit, 1);
            if (gate.drawMode == SpriteDrawMode.Tiled)
                gate.size = new Vector2(2.5f / unit, gate.sprite.bounds.size.y);
            gate.color = IsOpen ? new Color(.2f, 1, .9f) : Color.white;
        }

        public void SetOpen(bool open)
        {
            open = open && destination >= 0 && RemainingRequirements == 0;
            IsOpen = open;
            barrier.enabled = !open;
            DrawGate();
            // An open door leaves a low threshold, so its state is readable without color.
            panel.transform.localScale = new Vector3(.4f, open ? .25f : 2.5f, 1);
            panel.transform.localPosition = new Vector3(0, open ? -1.15f : 0, 0);
            panel.color = destination < 0 ? new Color(.3f, .39f, .42f) : open ? new Color(.3f, .75f, .65f, .4f) : new Color(.65f, .29f, .25f);
        }
        public bool HasCrossed(Vector2 position)
        {
            Vector2 offset = position - (Vector2)transform.position;
            Vector2 tangent = new Vector2(-Outward.y, Outward.x);
            return IsOpen && Mathf.Abs(Vector2.Dot(offset, tangent)) < 1.25f && Vector2.Dot(offset, Outward) >= -.3f;
        }
        public override bool Interact(RunSession session) => session.UseDoor(this);
    }
}
