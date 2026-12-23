using UnityEngine;

namespace ElUltimoDescenso
{
    internal static class NordicArt
    {
        // Atlas row order follows EnemyKind. The sixth cell is the carved pillar.
        static readonly Sprite[] cells = new Sprite[6];
        static readonly Sprite[] floors = new Sprite[2];
        static Sprite hero;

        static Sprite Slice(Texture2D atlas, Rect rect, float width)
        {
            return Sprite.Create(atlas, rect, Vector2.one * .5f, rect.width / width,
                0, SpriteMeshType.FullRect);
        }

        public static Sprite Hero()
        {
            if (hero == null)
            {
                var t = Resources.Load<Texture2D>("Arte/BjornCenital");
                if (t != null) hero = Slice(t, new Rect(0, 0, t.width, t.height),
                    1.38f * 1.30f * t.width / t.height);
            }
            return hero;
        }

        public static Sprite Cell(int index)
        {
            if (index < 0 || index >= cells.Length) return null;
            if (cells[index] == null)
            {
                var t = Resources.Load<Texture2D>("Arte/Guardianes");
                if (t == null) return null;
                float w = t.width / 3f, h = t.height / 2f;
                Rect rect = index == 5 ? new Rect(1133, 102, 290, 312) :
                    new Rect(index % 3 * w + 6, (1 - index / 3) * h + 6, w - 12, h - 12);
                cells[index] = Slice(t, rect, index == 5 ? 1 : 1.77f);
            }
            return cells[index];
        }

        static Sprite Surface(bool home)
        {
            int i = home ? 1 : 0;
            if (floors[i] == null)
            {
                var t = Resources.Load<Texture2D>("Arte/Suelos");
                if (t == null) return null;
                float h = t.height / 2f;
                floors[i] = Slice(t, new Rect(0, i * h + 2, t.width, h - 4), 1);
            }
            return floors[i];
        }

        // Keep the square sprite used by procedural markers and all collider transforms intact.
        static void Cover(SpriteRenderer source, Sprite art, Color tint)
        {
            if (art == null || !source.enabled) return;
            var layer = new GameObject("Revestimiento").AddComponent<SpriteRenderer>();
            layer.transform.SetParent(source.transform, false);
            var size = art.bounds.size;
            layer.transform.localScale = new Vector3(1 / size.x, 1 / size.y, 1);
            layer.sprite = art;
            layer.sharedMaterial = source.sharedMaterial;
            layer.sortingLayerID = source.sortingLayerID;
            layer.sortingOrder = source.sortingOrder;
            layer.color = tint;
            source.enabled = false;
        }

        public static void Decorate(RoomController room, int index)
        {
            var floor = Surface(room.IsBase);
            if (floor == null) return;
            bool deep = RunPlan.RegionOf(index) == 2;
            foreach (var r in room.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (r.name == "Suelo")
                {
                    RoomArt.Furnish(room, r, index);
                    Cover(r, floor, deep ? new Color(.72f,.68f,.95f) : Color.white);
                }
                else if (r.name == "Obstáculo" || r.name.StartsWith("Pilar "))
                {
                    var size = r.transform.localScale;
                    if (Mathf.Max(size.x, size.y) > 1.45f * Mathf.Min(size.x, size.y))
                        RoomArt.Masonry(r, Color.white);
                    else Cover(r, Cell(5), new Color(.68f,.72f,.79f));
                }
                else if (r.TryGetComponent<UpgradeAltar>(out var altar))
                    RoomArt.Place(altar, RoomArt.Item.Upgrade, 1.42f);
                else if (r.name == "Camino al descenso")
                    r.enabled = false;
                else if (r.name.StartsWith("Muro ") || r.name == "Norte" || r.name == "Sur")
                    RoomArt.Masonry(r, room.IsBase ? new Color(.96f,.72f,.49f) : deep ? new Color(.61f,.69f,.99f) : new Color(.89f,.83f,.77f));
            }
        }
    }
}
