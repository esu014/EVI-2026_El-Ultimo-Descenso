using UnityEngine;
using UnityEngine.UIElements;

namespace ElUltimoDescenso
{
    internal sealed class RouteView : VisualElement
    {
        static readonly Color Gold = new Color(1f,.79f,.37f), Ice = new Color(.38f,.9f,.88f);
        static readonly Color Danger = new Color(1f,.47f,.36f), Fog = new Color(.68f,.77f,.82f);
        static readonly Color Ink = new Color(.045f,.073f,.09f);
        readonly bool compact;
        DescentMap map;
        public RouteView(bool mini)
        {
            compact = mini;
            name = mini ? "minimap" : "route-map";
            pickingMode = PickingMode.Ignore;
            style.backgroundColor = new Color(.022f,.04f,.055f,.93f);
            style.height = mini ? 106 : 226;
            style.flexShrink = 0;
            style.marginBottom = mini ? 0 : 10;
            generateVisualContent += Draw;
            if (!mini) RegisterCallback<GeometryChangedEvent>(_ => PositionLabels());
        }
        public void Show(DescentMap next)
        {
            if (next == map) return;
            map = next;
            Clear();
            if (map != null && !compact)
                for (int i = 0; i < map.Order.Count; i++)
                {
                    var label = new Label((i+1).ToString("00")) { pickingMode = PickingMode.Ignore };
                    label.style.position = Position.Absolute;
                    label.style.width = 32; label.style.height = 18;
                    label.style.marginLeft = label.style.marginTop = 0;
                    label.style.unityTextAlign = TextAnchor.MiddleCenter;
                    label.style.fontSize = 12;
                    label.style.color = map.Order[i] == map.Current ? Gold : Fog;
                    Add(label);
                }
            if (!compact) PositionLabels();
            MarkDirtyRepaint();
        }

        void PositionLabels()
        {
            if (map == null || !(contentRect.width > 0)) return;
            var layout = new Layout(map, contentRect, compact);
            for (int i = 0; i < childCount; i++)
            {
                var center = layout.Point(map.Order[i]);
                bool below = false;
                foreach (var edge in map.Paths)
                {
                    int other = edge.from == map.Order[i] ? edge.to : edge.to == map.Order[i] ? edge.from : -1;
                    if (other >= 0 && map.Positions[other] == map.Positions[map.Order[i]] + Vector2Int.down)
                        below = true;
                }
                this[i].style.left = center.x - 16 + (below ? 16 : 0);
                this[i].style.top = center.y + layout.radius + 3;
            }
        }

        readonly struct Layout
        {
            readonly DescentMap map;
            readonly float midX, midY, dx, dy;
            public readonly float radius;
            public Layout(DescentMap map, Rect contentRect, bool compact)
            {
                this.map = map;
                var current = map.Positions[map.Current];
                int minX = current.x, maxX = current.x, minY = current.y, maxY = current.y;
                foreach (var v in map.Positions.Values)
                {
                    minX = Mathf.Min(minX,v.x); maxX = Mathf.Max(maxX,v.x);
                    minY = Mathf.Min(minY,v.y); maxY = Mathf.Max(maxY,v.y);
                }
                dx = Mathf.Min(compact ? 38 : 86, (contentRect.width - 44) / Mathf.Max(1,compact ? 4 : maxX-minX));
                dy = compact ? 31 : 68;
                radius = compact ? 8 : Mathf.Min(15,dx*.32f);
                float cx = compact ? current.x : (minX + maxX) * .5f;
                float cy = compact ? current.y : (minY + maxY) * .5f;
                midX = contentRect.width * .5f - cx * dx;
                midY = contentRect.height * .5f + cy * dy - (compact ? 0 : 8);
            }
            public Vector2 Point(int id)
            {
                var cell = map.Positions[id];
                return new Vector2(midX + cell.x * dx, midY - cell.y * dy);
            }
        }

        void Draw(MeshGenerationContext ctx)
        {
            if (map == null || contentRect.width < 5) return;
            var p = ctx.painter2D;
            var current = map.Positions[map.Current];
            var layout = new Layout(map, contentRect, compact);
            float radius = layout.radius;
            Vector2 Point(int id) => layout.Point(id);
            bool Visible(int id) => !compact || Mathf.Abs(map.Positions[id].x-current.x) <= 2 &&
                Mathf.Abs(map.Positions[id].y-current.y) <= 1;
            void Line(Vector2 a, Vector2 b, Color color, float width = 2)
            {
                p.BeginPath(); p.strokeColor = color; p.lineWidth = width;
                p.MoveTo(a); p.LineTo(b); p.Stroke();
            }
            void Disk(Vector2 at, float r, Color color)
            {
                p.BeginPath(); p.fillColor = color;
                p.Arc(at,r,Angle.Degrees(0),Angle.Degrees(360)); p.Fill();
            }
            foreach (var edge in map.Paths)
            {
                if (!Visible(edge.from) || !Visible(edge.to)) continue;
                int a = map.Route.IndexOf(edge.from), b = map.Route.IndexOf(edge.to);
                bool highlight = a >= 0 && b >= 0 && Mathf.Abs(a-b)==1;
                Line(Point(edge.from), Point(edge.to), highlight ? Gold : new Color(.34f,.45f,.48f), highlight ? 3 : 2);
            }
            foreach (var gate in map.Locks)
            {
                if (!Visible(gate.from)) continue;
                var dir = new Vector2(gate.direction.x,-gate.direction.y);
                var from = Point(gate.from);
                var stop = from + dir * (radius + (compact ? 8 : 13));
                var cross = Vector2.Perpendicular(dir) * 5;
                Line(from,stop,Danger);
                Line(stop-cross,stop+cross,Danger,4);
            }
            foreach (int id in map.Order)
            {
                if (!Visible(id)) continue;
                var c = Point(id);
                var room = map.Nodes[id];
                bool pending = room.Pending;
                Color color = pending ? Danger : room.IsCleared ? Ice : Fog;
                if (id == map.Current) Disk(c,radius+4,Gold);
                Disk(c,radius+1,Ink); Disk(c,radius,color); Disk(c,radius-2,Ink);
                Vector2 x = Vector2.right * radius * .48f, y = Vector2.up * radius * .48f;
                if (DescentMap.Boss(id))
                {
                    Line(c-x-y,c-x+y,color); Line(c+x-y,c+x+y,color);
                    Line(c-x+y,c+x+y,color); Line(c-x-y,c,color); Line(c,c+x-y,color);
                }
                else if (pending)
                {
                    Line(c-x-y,c+x+y,color); Line(c-x+y,c+x-y,color);
                }
                else if (room.RequiresNarrative || id == 0)
                {
                    Line(c-x,c-y,Gold); Line(c-y,c+x,Gold); Line(c+x,c+y,Gold); Line(c+y,c-x,Gold);
                }
                else if (DescentMap.Refuge(id))
                {
                    Line(c-x,c+x,color); Line(c-y,c+y,color);
                }
                else if (room.IsCleared)
                {
                    Line(c-x,c-x*.25f+y,color); Line(c-x*.25f+y,c+x-y,color);
                }
                if (room.HasMapAltar && id != 0 && !room.RequiresNarrative)
                    Disk(c+new Vector2(-radius,-radius),compact ? 3 : 4,Ice);
                if (room.HasMapLoot) Disk(c+new Vector2(radius,-radius),compact ? 3 : 4,Gold);
            }
        }
    }
}
