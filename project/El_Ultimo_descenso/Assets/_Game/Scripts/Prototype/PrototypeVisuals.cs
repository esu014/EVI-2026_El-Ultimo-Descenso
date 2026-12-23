using UnityEngine;

namespace ElUltimoDescenso
{
    public static class PrototypeVisuals
    {
        static Material lineMaterial;
        public static LineRenderer NewLine(string name, Transform parent, Color color, float width)
        {
            if (lineMaterial == null)
            {
                lineMaterial = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
                lineMaterial.hideFlags = HideFlags.HideAndDontSave;
            }
            var line = new GameObject(name).AddComponent<LineRenderer>();
            line.transform.SetParent(parent, false);
            line.sharedMaterial = lineMaterial;
            line.useWorldSpace = true;
            line.startColor = line.endColor = color;
            line.startWidth = line.endWidth = width;
            line.sortingOrder = 20;
            line.numCapVertices = 4;
            return line;
        }
        public static void DrawSector(LineRenderer line, Vector2 origin, Vector2 direction, float radius, float angle)
        {
            bool circle = angle >= 360f;
            int segments = circle ? 64 : 24;
            int offset = circle ? 0 : 1;
            line.positionCount = segments + 1 + 2 * offset;
            if (!circle) line.SetPosition(0, origin);
            float heading = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            for (int i = 0; i <= segments; i++)
            {
                float a = (heading - angle * .5f + angle * i / segments) * Mathf.Deg2Rad;
                line.SetPosition(i + offset, origin + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
            }
            if (!circle) line.SetPosition(segments + 2, origin);
        }
    }

}
