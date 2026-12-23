using UnityEngine;

namespace ElUltimoDescenso
{
    internal static class RoomArt
    {
        internal enum Item { Healing, Memories, Blessing, Upgrade, Story, Fire, Chain, Rubble }
        internal enum Tile { Masonry, Gate, Rest, Spikes }
        static readonly Sprite[] items = new Sprite[8], tiles = new Sprite[4];

        static Sprite Slice(Texture2D t, Rect rect, float width) =>
            Sprite.Create(t, rect, Vector2.one * .5f, rect.width / width, 0, SpriteMeshType.FullRect);

        public static Sprite Icon(Item item)
        {
            int i = (int)item;
            if (items[i] == null)
            {
                var t = Resources.Load<Texture2D>(i < 4 ? "Arte/Reliquias" : "Arte/Detalles");
                if (t == null) return null;
                float w = t.width / 2f, h = t.height / 2f;
                items[i] = Slice(t, new Rect(i % 2 * w + 2, (1 - (i % 4) / 2) * h + 2, w - 4, h - 4), 1);
            }
            return items[i];
        }

        public static void Furnish(RoomController room, SpriteRenderer floor, int index)
        {
            if (room.transform.Find("Ambiente") != null) return;
            var group = new GameObject("Ambiente").transform;
            group.SetParent(room.transform, false);
            group.gameObject.AddComponent<HallAtmosphere>().Build(floor.sharedMaterial,RunPlan.RegionOf(index),index);
            void PlaceDetail(Item kind, float x, float y, float width, int order)
            {
                var detail = new GameObject(kind.ToString()).AddComponent<SpriteRenderer>();
                detail.transform.SetParent(group, false);
                detail.transform.localPosition = new Vector3(x, y, 0);
                detail.transform.localScale = Vector3.one * width;
                detail.sprite = Icon(kind);
                detail.sharedMaterial = floor.sharedMaterial;
                detail.sortingOrder = order;
            }
            foreach (int side in new[] { -1, 1 })
            {
                if (!room.IsBase)
                    PlaceDetail(side < 0 ? Item.Rubble : Item.Chain, side * 8.22f, side * 4.26f, 1.03f, -7);
            }
        }

        public static Sprite Surface(Tile tile)
        {
            int i = (int)tile;
            if (tiles[i] == null)
            {
                var t = Resources.Load<Texture2D>("Arte/Fortaleza");
                if (t == null) return null;
                // The raised spikes occupy slightly more than a quarter of the sheet.
                float top = i == 3 ? .733f : i * .25f;
                float bottom = i == 2 ? .733f : (i + 1) * .25f;
                float x = i >= 2 ? .25f : 0;
                var rect = new Rect(t.width * x + 2, t.height * (1 - bottom) + 2,
                    t.width * (1 - 2 * x) - 4, t.height * (bottom - top) - 4);
                tiles[i] = Slice(t, rect, 1);
            }
            return tiles[i];
        }

        public static SpriteRenderer Place(Component root, Item kind, float diameter)
        {
            if (root == null) return null;
            var existing = root.transform.Find("Reliquia");
            if (existing != null) return existing.GetComponent<SpriteRenderer>();
            var sprite = Icon(kind);
            var originals = root.GetComponentsInChildren<SpriteRenderer>(true);
            if (sprite == null || originals.Length == 0) return null;
            var icon = new GameObject("Reliquia").AddComponent<SpriteRenderer>();
            icon.transform.SetParent(root.transform, false);
            var scale = root.transform.lossyScale;
            icon.transform.localScale = new Vector3(diameter / scale.x, diameter / scale.y, 1);
            icon.sprite = sprite;
            icon.sharedMaterial = originals[0].sharedMaterial;
            icon.sortingOrder = 3;
            foreach (var original in originals) original.enabled = false;
            return icon;
        }

        public static void Float(SpriteRenderer icon, float clock, float left = float.PositiveInfinity)
        {
            if (icon == null) return;
            float y = .075f * Mathf.Sin(clock * 3.2f) / icon.transform.parent.lossyScale.y;
            icon.transform.localPosition = new Vector3(0, y, 0);
            float alpha = left > 5 ? 1 : .65f + .35f * Mathf.Cos(left * Mathf.PI * 4);
            icon.color = new Color(1, 1, 1, alpha);
        }

        // Draw at native proportions in world units. Only the last tile is clipped.
        public static void Masonry(SpriteRenderer source, Color tint)
        {
            var stone = Surface(Tile.Masonry);
            if (stone == null || !source.enabled) return;
            var size = source.transform.localScale;
            bool vertical = size.y > size.x;
            float length = Mathf.Max(size.x, size.y), thickness = Mathf.Min(size.x, size.y);
            var band = new GameObject("Revestimiento").AddComponent<SpriteRenderer>();
            band.transform.SetParent(source.transform, false);
            if (vertical) band.transform.localRotation = Quaternion.Euler(0, 0, 90);
            float unit = thickness / stone.bounds.size.y;
            band.transform.localScale = new Vector3(unit / length, unit / thickness, 1);
            band.sharedMaterial = source.sharedMaterial;
            band.sprite = stone;
            band.drawMode = SpriteDrawMode.Tiled;
            band.tileMode = SpriteTileMode.Continuous;
            band.size = new Vector2(length / unit, thickness / unit);
            band.sortingOrder = source.sortingOrder;
            band.color = tint;
            source.enabled = false;
        }
    }
}
