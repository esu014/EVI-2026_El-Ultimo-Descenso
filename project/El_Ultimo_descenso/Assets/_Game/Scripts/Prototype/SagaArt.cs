using UnityEngine;
using UnityEngine.UIElements;

namespace ElUltimoDescenso
{
    // All coordinates are in panel units. Decorations never receive input.
    internal static class SagaArt
    {
        static readonly Color Brass = new Color(.83f,.62f,.34f);
        static readonly Color Light = new Color(1,.86f,.58f);
        static readonly Color Bronze = new Color(.49f,.36f,.22f);
        static readonly Color Iron = new Color(.035f,.075f,.10f);
        static readonly Color Red = new Color(.66f,.22f,.16f);

        static void Path(Painter2D p, Color color, float width, params Vector2[] points)
        {
            p.BeginPath();
            p.MoveTo(points[0]);
            for (int i=1; i<points.Length; i++) p.LineTo(points[i]);
            if (width == 0)
            {
                p.ClosePath();
                p.fillColor = color;
                p.Fill();
            }
            else
            {
                p.strokeColor = color;
                p.lineWidth = width;
                p.Stroke();
            }
        }

        // Compact knotwork for the in-game panels, drawn only when the mesh changes.
        public static void Rivets(MeshGenerationContext c)
        {
            var p = c.painter2D;
            var r = c.visualElement.localBound;
            foreach (int x in new[] {-1,1})
            foreach (int y in new[] {-1,1})
            {
                Vector2 V(float a,float b) => new Vector2(x < 0 ? a : r.width-a,y < 0 ? b : r.height-b);
                Path(p,Brass,1.6f,V(1,17),V(1,1),V(22,1));
                Path(p,Brass,1.2f,V(2,12),V(12,2));
                Path(p,Light,0,V(3,5),V(5,3),V(7,5),V(5,7));
            }
        }

        public static void Shield(MeshGenerationContext c)
        {
            var p = c.painter2D;
            Vector2 V(float x,float y) => new Vector2(32+x,32+y);
            void Disc(float radius, Color tint)
            {
                p.BeginPath();
                p.Arc(V(0,0),radius,Angle.Degrees(0),Angle.Degrees(360));
                p.fillColor=tint;
                p.Fill();
            }
            Disc(30,Brass); Disc(28,Iron); Disc(26,Bronze); Disc(23,new Color(.44f,.105f,.08f));
            for (int i=0; i<8; i++)
            {
                float a=i*Mathf.PI/4;
                Vector2 d=new Vector2(Mathf.Sin(a),Mathf.Cos(a));
                Vector2 n=new Vector2(d.y,-d.x);
                Vector2 center=V(0,0);
                Path(p,Iron,0,center,center+22*d,center+15*d+15*n);
                Path(p,Light,0,center+28*d,center+26*d+1.6f*n,center+24*d,center+26*d-1.6f*n);
            }
            Disc(13,Brass); Disc(11,Iron);
            Path(p,Light,2,V(0,8),V(0,-8),V(5,-3),V(0,0),V(5,4),V(0,8));
        }

        public static void Weapon(MeshGenerationContext c)
        {
            var p=c.painter2D;
            Vector2 V(float x,float y) => new Vector2(x,y);
            if (c.visualElement.name == "axe-icon")
            {
                Path(p,Brass,3,V(5,28),V(24,4));
                Path(p,Light,0,V(12,4),V(22,6),V(28,15),V(29,20),V(23,25),V(17,26),V(19,18),V(16,12),V(9,9));
                Path(p,Bronze,1.6f,V(19,21),V(24,19),V(27,15));
            }
            else
            {
                var ice = new Color(.53f,.88f,.95f);
                Path(p,ice,0,V(2,7),V(26,7),V(30,12),V(15,26),V(10,26),V(24,12),V(8,12));
                Path(p,ice,0,V(3,15),V(18,15),V(14,19),V(8,19));
            }
        }

        public static void Frame(MeshGenerationContext c)
        {
            var r = c.visualElement.contentRect;
            var p = c.painter2D;
            foreach (int x in new[]{-1,1})
            foreach (int y in new[]{-1,1})
            {
                Vector2 V(float a,float b) => new Vector2(
                    x < 0 ? r.xMin-28+a : r.xMax+28-a,
                    y < 0 ? r.yMin-24+b : r.yMax+24-b);
                Path(p,Bronze,1,V(r.width/2+28,7),V(23,7),V(7,23),V(7,r.height/2+24));
                Path(p,Brass,2,V(48,12),V(28,12),V(18,22),V(5,9),V(9,5),V(22,18),V(12,28),V(12,48));
                Path(p,Light,0,V(7,49),V(10,55),V(7,61),V(4,55));
                Path(p,Light,0,V(49,7),V(55,10),V(61,7),V(55,4));
                Path(p,Brass,1.5f,V(28,7),V(34,1),V(40,7),V(34,13),V(28,7));
            }
        }

        public static void Studs(MeshGenerationContext c)
        {
            var e = c.visualElement;
            var r = e.contentRect;
            if (r.width < 220 || !(e is Button button) || button.text.Length * 12 + 60 > r.width) return;
            var p = c.painter2D;
            var tint = e.resolvedStyle.borderTopColor;
            foreach (int side in new[]{-1,1})
            {
                Vector2 V(float x,float y) => new Vector2(side < 0 ? r.xMin+x : r.xMax-x,r.center.y+y);
                Path(p,tint,1.6f,V(3,0),V(10,-7),V(17,0),V(10,7),V(3,0));
                Path(p,tint,0,V(7,0),V(10,-3),V(13,0),V(10,3));
                Path(p,tint,1.5f,V(14,-7),V(21,0),V(14,7));
            }
        }

        public static void Crest(MeshGenerationContext c)
        {
            var p = c.painter2D;
            var r = c.visualElement.contentRect;
            float scale = Mathf.Min(1,r.width/190);
            Vector2 V(float x,float y) => r.center + new Vector2(x,y)*scale;
            foreach (int s in new[]{-1,1})
            {
                float edge = Mathf.Min(190,r.width*.45f);
                Path(p,Bronze,1,V(73*s,12),V(edge*s,12));
                Path(p,Brass,0,V(73*s,12),V(83*s,9),V(93*s,12),V(83*s,15));
                Path(p,Brass,1.5f,V(2*s,32),V(12*s,29),V(22*s,32),V(32*s,29),V(42*s,32),V(52*s,30));
            }
            // Mast, rigging, square sail and pennant.
            Path(p,Brass,2,V(-48,11),V(0,-29),V(46,12));
            Path(p,Light,3,V(0,-40),V(0,14));
            Path(p,Red,0,V(0,-40),V(21,-37),V(0,-32));
            for (int i=0; i<7; i++)
            {
                int x = i*8-28;
                Path(p,i%2==0 ? Red : Light,0,V(x,-26),V(x+8,-26),V(x+12,-12),
                    V(x+9,4),V(x+1,4),V(x+4,-12));
            }
            Path(p,Brass,2,V(-33,-27),V(33,-27));
            Path(p,Brass,0,V(-64,-4),V(-55,0),V(-47,8),V(46,8),V(52,1),
                V(51,-11),V(58,-18),V(57,-25),V(64,-18),V(72,-14),V(69,-9),
                V(62,-12),V(58,-9),V(59,2),V(48,16),V(32,25),V(-30,25),V(-49,17));
            Path(p,Iron,0,V(60,-16),V(64,-15),V(62,-13));
            Path(p,Iron,0,V(-45,11),V(44,11),V(29,22),V(-28,22));
            for (int i=-2; i<=2; i++)
            {
                p.BeginPath();
                p.Arc(V(i*15,14),6*scale,Angle.Degrees(0),Angle.Degrees(360));
                p.fillColor = i%2==0 ? Red : Iron;
                p.Fill();
                p.lineWidth = 1.5f;
                p.strokeColor = Light;
                p.Stroke();
                Path(p,Light,2,V(i*15-1,14),V(i*15+1,14));
            }
        }

        public static void Pines(Painter2D p,float w,float h)
        {
            var random = new System.Random(351);
            for (int i=0;i<62;i++)
            {
                float x=(float)random.NextDouble()*w;
                float size=h*(.12f+.25f*Mathf.Abs(2*x/w-1))*(.4f+.6f*(float)random.NextDouble());
                for(int j=0;j<4;j++)
                {
                    float d=size*(.08f+j*.035f), y=h-size+j*size*.18f;
                    Path(p,Iron,0,new Vector2(x,y),new Vector2(x-d,y+size*.46f),new Vector2(x+d,y+size*.46f));
                }
            }
        }
    }
}
