using UnityEngine;
using UnityEngine.Rendering;

namespace ElUltimoDescenso
{
    // Five rigid pieces from the original atlas. Each row describes four seams, from
    // left to right, at a given height. Adjacent rows form trapezoids in texture space.
    internal sealed class LimbRig
    {
        sealed class Pattern
        {
            public readonly Sprite[] Parts = new Sprite[5];
            public readonly Vector2[] Pivots = new Vector2[5];
            public readonly Vector2 Grip;

            public Pattern(Sprite original, bool hero, Vector2 shoulder, Vector2 hip,
                Vector2 otherHip, Vector2 otherShoulder, Vector2 grip, params int[] rows)
            {
                Rect rect = original.rect;
                float inset = hero ? 0 : 6 * 270f / 512;
                float sx = rect.width / ((hero ? 320 : 270) - 2*inset) / original.pixelsPerUnit;
                float sy = rect.height / ((hero ? 350 : 270) - 2*inset) / original.pixelsPerUnit;
                Vector2 Local(Vector2 point) => new Vector2(
                    (point.x - (hero ? 160 : 135))*sx, ((hero ? 175 : 135) - point.y)*sy);
                Vector2 Pixel(float x,float y) => new Vector2(
                    Mathf.Clamp((x-inset)*sx*original.pixelsPerUnit,0,rect.width),
                    Mathf.Clamp(rect.height-(y-inset)*sy*original.pixelsPerUnit,0,rect.height));
                Pivots[0] = Local(shoulder);
                Pivots[1] = Local(hip);
                Pivots[3] = Local(otherHip);
                Pivots[4] = Local(otherShoulder);
                Grip = Local(grip) - Pivots[0];
                int n = rows.Length/5;
                for (int k = 0; k < 5; k++)
                {
                    var vertices = new Vector2[n*2];
                    var triangles = new System.Collections.Generic.List<ushort>();
                    for (int j = 0; j < n; j++)
                    {
                        int r = j * 5;
                        float y = rows[r];
                        float left = k == 0 ? inset : rows[r+k];
                        float right = k == 4 ? (hero ? 320 : 270)-inset : rows[r+k+1];
                        // Exclude loose cape edges from the moving forearms.
                        if (k == 0 && !hero) left = Mathf.Min(right, shoulder.x - 26);
                        if (k == 4 && !hero && otherShoulder.x >= 200) right = Mathf.Max(left,otherShoulder.x + 25);
                        int i = j*2;
                        vertices[i] = Pixel(left,y);
                        vertices[i+1] = Pixel(right,y);
                        if (j == 0) continue;
                        if (vertices[i-2].x < vertices[i-1].x)
                            triangles.AddRange(new ushort[]{(ushort)(i-2),(ushort)(i-1),(ushort)i});
                        if (left < right)
                            triangles.AddRange(new ushort[]{(ushort)(i-1),(ushort)(i+1),(ushort)i});
                    }
                    var pivot = new Vector2(.5f + Pivots[k].x*original.pixelsPerUnit/rect.width,
                        .5f + Pivots[k].y*original.pixelsPerUnit/rect.height);
                    var part = Sprite.Create(original.texture, rect, pivot, original.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                    part.name = "Armadura " + k;
                    part.OverrideGeometry(vertices, triangles.ToArray());
                    Parts[k] = part;
                }
            }
        }

        // Coordinates measured on a 320 x 350 hero and 270 x 270 enemy cells, origin top left.
        static Pattern Cut(Sprite s, int id)
        {
            Vector2 V(int x,int y) => new Vector2(x,y);
            switch (id)
            {
                case 0: // Björn: the axe head overlaps the left boot.
                    return new Pattern(s,true,V(67,164),V(119,235),V(187,235),V(239,170),V(67,219),
                        0,0,0,320,320, 137,0,0,320,320, 147,47,47,275,275,
                        170,82,82,218,218, 198,84,84,218,218, 224,82,82,222,222,
                        234,91,91,218,218, 242,109,133,170,215, 254,121,147,163,216,
                        268,105,147,161,222, 282,91,148,161,226, 304,90,150,160,230,
                        326,92,150,160,230, 350,92,150,160,230);
                case 1: // Red warrior and sword
                    return new Pattern(s,false,V(68,122),V(108,186),V(164,186),V(198,124),V(64,171),
                        4,4,4,266,266, 102,4,4,266,266, 117,58,58,205,205,
                        134,83,83,184,184, 159,82,82,184,184, 177,81,81,185,185,
                        187,86,120,154,192, 202,96,129,148,195, 220,103,129,147,199,
                        242,109,129,147,199, 266,110,129,147,199);
                case 2: // Hooded watcher, bow on the right
                    return new Pattern(s,false,V(88,116),V(118,189),V(171,183),V(190,117),V(81,168),
                        4,4,4,266,266, 86,4,4,222,222, 111,73,73,187,187,
                        136,103,103,176,176, 173,92,92,170,170, 192,79,119,154,161,
                        211,74,134,148,175, 240,71,134,144,191, 266,71,134,144,191);
                case 3: // Custodian
                    return new Pattern(s,false,V(62,135),V(102,189),V(166,189),V(204,135),V(63,180),
                        4,4,4,266,266, 114,4,4,266,266, 132,41,41,224,224,
                        148,80,80,188,188, 180,79,79,190,190, 195,71,114,154,193,
                        218,64,114,151,202, 249,61,111,152,204, 266,61,111,152,204);
                case 4: // Armored guardian: the shield belongs to the off hand.
                    return new Pattern(s,false,V(56,126),V(99,187),V(163,191),V(181,123),V(53,175),
                        4,4,4,266,266, 90,4,4,211,211, 109,4,4,166,166,
                        131,62,62,148,148, 153,73,73,136,136, 179,70,70,136,136,
                        191,70,111,138,139, 211,64,120,141,148, 231,61,120,140,171,
                        242,61,120,140,203, 266,61,120,140,203);
                default: // Binding guardian
                    return new Pattern(s,false,V(71,129),V(108,192),V(158,192),V(200,129),V(70,174),
                        4,4,4,266,266, 114,4,4,266,266, 136,79,79,189,189,
                        161,94,94,178,178, 184,89,89,183,183, 197,82,115,153,190,
                        222,76,121,148,196, 251,73,121,147,194, 266,73,121,147,194);
            }
        }

        static readonly Pattern[] patterns = new Pattern[6];
        static readonly string[] names = { "Brazo del arma", "Pierna derecha", "Torso", "Pierna izquierda", "Brazo de apoyo" };
        // Fixed fur and mail overlap the joints. The skirt sits behind both arms.
        static Sprite Mantle(Sprite source, int id)
        {
            int[] rows;
            switch (id)
            {
                case 0: rows = new[]{0,0,320, 159,0,320, 185,51,262, 204,82,232,
                    224,86,219, 247,93,217, 262,104,210, 271,124,191}; break;
                case 1: rows = new[]{4,4,266, 128,4,266, 143,31,240, 151,64,207,
                    173,78,190, 195,91,188, 208,103,179}; break;
                case 2: rows = new[]{4,4,266, 106,4,266, 151,30,188, 184,43,173, 212,80,170}; break;
                case 3: rows = new[]{4,4,266, 139,4,266, 157,24,239, 177,72,194,
                    203,64,203, 220,78,192}; break;
                case 4: rows = new[]{4,4,266, 114,4,266, 134,31,161, 150,43,145,
                    171,69,144, 196,63,172, 210,69,172}; break;
                default: rows = new[]{4,4,266, 145,4,266, 171,17,253, 195,30,239, 220,77,189}; break;
            }
            var rect = source.rect;
            var points = new Vector2[rows.Length/3*2];
            var indices = new ushort[(points.Length-2)*3];
            for (int j=0; j<points.Length; j++)
            {
                int row = j/2*3;
                float inset = id == 0 ? 0 : 6*270f/512;
                float x = (rows[row+1+j%2]-inset) / ((id == 0 ? 320 : 270)-2*inset);
                float y = (rows[row]-inset) / ((id == 0 ? 350 : 270)-2*inset);
                points[j] = new Vector2(rect.width*x,rect.height*(1-y));
                if (j<2) continue;
                int a=(j-2)*3;
                indices[a]=(ushort)(j-2);
                indices[a+1]=(ushort)(j%2 == 0 ? j-1 : j);
                indices[a+2]=(ushort)(j%2 == 0 ? j : j-1);
            }
            var mail = Sprite.Create(source.texture,rect,Vector2.one*.5f,source.pixelsPerUnit,0,SpriteMeshType.FullRect);
            mail.OverrideGeometry(points,indices);
            return mail;
        }

        static Sprite Sword()
        {
            // Keep the bevels, guard and point of the warrior's own short sword.
            var source = NordicArt.Cell((int)EnemyKind.Warrior);
            float unit = source.texture.width / 810f;
            var rect = new Rect(52*unit,source.texture.height-251*unit,62*unit,82*unit);
            var sword = Sprite.Create(source.texture,rect,new Vector2(14/62f,76/82f),82*unit/.61f,0,SpriteMeshType.FullRect);
            Vector2 V(float x,float y) => new Vector2((x-52)*unit,(251-y)*unit);
            sword.OverrideGeometry(new[]{V(53,179),V(77,170),V(85,182),V(69,190),
                V(101,214),V(109,248),V(88,234)},
                new ushort[]{0,1,2,0,2,3,3,2,4,3,4,6,6,4,5});
            return sword;
        }

        static Sprite blade;
        static readonly Sprite[] mantles = new Sprite[6];
        readonly Pattern cut;
        readonly SpriteRenderer[] parts = new SpriteRenderer[5];
        readonly SpriteRenderer edge, mail;
        readonly int id;
        float returnAt = -1;
        float swingAngle, lastCut;

        public LimbRig(SpriteRenderer body, EnemyKind? kind)
        {
            id = kind.HasValue ? (int)kind.Value + 1 : 0;
            if (patterns[id] == null || patterns[id].Parts[2] == null)
                patterns[id] = Cut(body.sprite, id);
            cut = patterns[id];
            var group = body.gameObject.AddComponent<SortingGroup>();
            group.sortingOrder = body.sortingOrder;
            group.sortingLayerID = body.sortingLayerID;
            SpriteRenderer Layer(string title, Sprite shape, Transform parent, int order)
            {
                var view = new GameObject(title).AddComponent<SpriteRenderer>();
                view.transform.SetParent(parent,false);
                view.sharedMaterial = body.sharedMaterial;
                view.sortingLayerID = body.sortingLayerID;
                view.sprite = shape;
                view.sortingOrder = order;
                return view;
            }
            if (mantles[id] == null) mantles[id] = Mantle(body.sprite,id);
            mail = Layer("Manto",mantles[id],body.transform,0);
            body.sprite = cut.Parts[2];
            body.sortingOrder = 0;
            parts[2] = body;
            foreach (int i in new[]{0,1,3,4})
            {
                parts[i] = Layer(names[i],cut.Parts[i],body.transform,i == 0 ? 3 : i == 4 ? 1 : -1);
                parts[i].transform.localPosition = cut.Pivots[i];
            }
            if (id < 3) return;
            if (blade == null) blade = Sword();
            edge = Layer("Hoja corta",blade,parts[0].transform,4);
            edge.transform.localPosition = cut.Grip;
            edge.transform.localRotation = Quaternion.Euler(0,0,-12);
        }

        public void Reset() { returnAt = -1; swingAngle = 0; }

        public void Pose(float step, float windup, bool swinging, float progress, bool rush, bool dead)
        {
            if (dead) { Reset(); step = windup = 0; rush = swinging = false; }
            // The arm crosses the boots during the cut, then settles after the active frames.
            if (swinging)
            {
                lastCut = swingAngle = Mathf.SmoothStep(-32,62,progress * 1.25f);
                returnAt = Time.time;
            }
            else if (returnAt >= 0)
                swingAngle = Mathf.SmoothStep(lastCut,0,(Time.time-returnAt)/.17f);
            float arc = swinging ? swingAngle : swingAngle - 26*windup;
            if (id == 2) arc = -12*windup;
            float across = Mathf.Clamp01(arc / 62);
            float leg = step * (id == 2 || id == 5 ? .045f : .078f);
            float brace = rush ? 1 : windup;
            var tint = parts[2].color;
            mail.color = tint;
            for (int i=0; i<5; i++)
            {
                if (i == 2) continue;
                parts[i].color = tint;
                Vector2 pos = cut.Pivots[i];
                float angle;
                if (i == 1 || i == 3)
                {
                    float sign = i == 1 ? 1 : -1;
                    pos.y += sign * (leg - .05f * brace);
                    angle = sign * (5*step + 7*brace);
                }
                else if (i == 0)
                {
                    angle = arc + 10*step + 8*brace;
                    pos += new Vector2(.12f*across, -.14f*across - leg*.62f + .035f*windup);
                }
                else
                {
                    angle = -8*step + (id == 4 ? 10 : 19)*across - 7*brace;
                    pos.y += leg*.62f + .06f*across - .06f*brace;
                }
                parts[i].transform.localPosition = pos;
                parts[i].transform.localRotation = Quaternion.Euler(0,0,angle);
            }
            if (edge != null)
            {
                edge.color = tint * (id == 5 ? new Color(1,.51f,.82f) : new Color(.86f,.91f,1));
            }
        }
    }
}
