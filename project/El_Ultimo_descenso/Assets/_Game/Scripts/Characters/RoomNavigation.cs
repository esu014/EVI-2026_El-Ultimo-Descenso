using System.Collections.Generic;
using UnityEngine;

namespace ElUltimoDescenso
{
    // Small navigation grid for the fixed prototype room; ignores living actors.
    public sealed class RoomNavigation
    {
        const float Cell = .6f;
        const int Width = 29, Height = 15;
        readonly bool[] open = new bool[Width * Height];
        readonly Vector2 bottomLeft = new Vector2(-8.4f, -4.2f);
        readonly int[] previous = new int[Width * Height];
        readonly Queue<int> queue = new Queue<int>(Width * Height);
        public RoomNavigation(float clearance = .43f)
        {
            Physics2D.SyncTransforms();
            var contacts = new List<Collider2D>(8);
            for (int i = 0; i < open.Length; i++)
            {
                open[i] = true;
                Physics2D.OverlapCircle(Position(i), clearance, SolidFilter, contacts);
                foreach (var collider in contacts)
                    if (!collider.isTrigger && collider.GetComponentInParent<Health>() == null) { open[i] = false; break; }
            }
        }
        // Match the default query layers, excluding pickups and door triggers.
        internal static readonly ContactFilter2D SolidFilter = new ContactFilter2D
        { useTriggers = false, useLayerMask = true, layerMask = Physics2D.DefaultRaycastLayers };
        Vector2 Position(int i) => bottomLeft + new Vector2(i % Width, i / Width) * Cell;
        int Nearest(Vector2 position)
        {
            int nearest = -1; float distance = float.PositiveInfinity;
            for (int i = 0; i < open.Length; i++)
                if (open[i] && (Position(i) - position).sqrMagnitude < distance)
                { nearest = i; distance = (Position(i) - position).sqrMagnitude; }
            return nearest;
        }
        public List<Vector2> FindPath(Vector2 from, Vector2 to)
        {
            var result = new List<Vector2>();
            FindPath(from, to, result);
            return result;
        }
        // Searches run synchronously. Each enemy owns its output, the grid owns scratch storage.
        internal void FindPath(Vector2 from, Vector2 to, List<Vector2> result)
        {
            result.Clear();
            int start = Nearest(from), goal = Nearest(to);
            if (start < 0 || goal < 0) return;
            for (int i = 0; i < previous.Length; i++) previous[i] = -1;
            queue.Clear(); queue.Enqueue(start); previous[start] = start;
            while (queue.Count > 0 && previous[goal] < 0)
            {
                int current = queue.Dequeue();
                int x = current % Width, y = current / Width;
                Visit(x - 1, y, current); Visit(x + 1, y, current);
                Visit(x, y - 1, current); Visit(x, y + 1, current);
            }
            if (previous[goal] < 0) return;
            for (int i = goal; i != start; i = previous[i]) result.Add(Position(i));
            result.Reverse();
            void Visit(int x, int y, int parent)
            {
                if (x < 0 || x >= Width || y < 0 || y >= Height) return;
                int next = y * Width + x;
                if (!open[next] || previous[next] >= 0) return;
                previous[next] = parent; queue.Enqueue(next);
            }
        }
    }
}
