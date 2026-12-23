using UnityEngine;

namespace ElUltimoDescenso
{
    internal sealed class HallAtmosphere : MonoBehaviour
    {
        static Sprite halo, mist, shield;
        readonly SpriteRenderer[] fires = new SpriteRenderer[4], lights = new SpriteRenderer[4];
        readonly SpriteRenderer[] veils = new SpriteRenderer[6], sparks = new SpriteRenderer[26];
        Material material;
        bool deep;
        float phase;

        static Sprite Paint(int size, System.Func<float,float,Color> paint)
        {
            var tex = new Texture2D(size,size,TextureFormat.RGBA32,false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size*size];
            for (int i=0;i<pixels.Length;i++)
                pixels[i] = paint((i%size+.5f)*2/size-1,(i/size+.5f)*2/size-1);
            tex.SetPixels32(pixels);
            tex.Apply(false,true);
            return Sprite.Create(tex,new Rect(0,0,size,size),Vector2.one*.5f,size,0,SpriteMeshType.FullRect);
        }
        static Color Buckler(float x,float y)
        {
            float r = Mathf.Sqrt(x*x+y*y);
            if (r>1) return Color.clear;
            float a = Mathf.Atan2(y,x);
            float light = .75f+.23f*(y-x)+.13f*Mathf.PerlinNoise(40*x,8*y);
            Color c = x*y>0 ? new Color(.21f,.33f,.36f) : new Color(.53f,.21f,.13f);
            if (Mathf.Abs(Mathf.Sin(x*11))<.08f) c *= .38f;
            if (r>.82f || r<.31f) c = new Color(.31f,.29f,.25f);
            if (r>.94f || Mathf.Abs(r-.81f)<.024f || Mathf.Abs(r-.29f)<.035f ||
                (r>.84f && Mathf.Cos(a*16)>.95f)) c = new Color(.98f,.74f,.38f);
            if (r<.23f) light += .6f-2*r;
            c *= light; c.a=1;
            return c;
        }
        SpriteRenderer Layer(string title,Sprite sprite,float x,float y,float width,float height,int order,Color color)
        {
            var view = new GameObject(title).AddComponent<SpriteRenderer>();
            view.transform.SetParent(transform,false);
            view.transform.localPosition = new Vector3(x,y,0);
            view.transform.localScale = new Vector3(width,height,1);
            view.sharedMaterial = material;
            view.sprite = sprite;
            view.color = color;
            view.sortingOrder = order;
            return view;
        }
        internal void Build(Material surface,int region,int room)
        {
            material = surface;
            deep = region==2;
            phase = room*2.37f;
            if (halo==null) halo = Paint(96,(x,y)=>new Color(1,1,1,Mathf.Pow(Mathf.Max(0,1-Mathf.Sqrt(x*x+y*y)),2)));
            if (mist==null) mist = Paint(192,(x,y)=>{
                float grain = Mathf.PerlinNoise(7+x*3,11+y*3)*.65f + Mathf.PerlinNoise(31+x*10,8+y*9)*.35f;
                return new Color(1,1,1,Mathf.Max(0,1-x*x-y*y)*Mathf.Clamp01(2*grain-.54f));
            });
            if (shield==null) shield = Paint(96,Buckler);
            for (int i=0;i<4;i++)
            {
                float x = i<2 ? -9.23f : 9.23f, y = i%2==0 ? -1.53f : 1.53f;
                Layer("Brasero",RoomArt.Icon(RoomArt.Item.Fire),x,y,.78f,.78f,2,
                    deep ? new Color(.56f,.31f,.44f) : Color.white);
                lights[i] = Layer("Resplandor",halo,x,y,3.85f,3.85f,3,Color.white);
                fires[i] = Layer("Llama",null,x,y+.08f,.23f,.23f,4,Color.white);
                fires[i].transform.localRotation = Quaternion.Euler(0,0,-90);
            }
            if (region!=0)
            {
                int side = room%2==0 ? 1 : -1;
                Layer("Caído",NordicArt.Cell(0),side*7.33f,-4.24f,.89f,.56f,-7,
                    new Color(.55f,.5f,.5f,.88f)).transform.localRotation = Quaternion.Euler(0,0,side*76);
                Layer("Escudo",shield,side*7.8f,-4.38f,.79f,.65f,-6,Color.white).transform.localRotation =
                    Quaternion.Euler(0,0,room*53);
                Layer("Cadena",RoomArt.Icon(RoomArt.Item.Chain),-side*7.5f,4.45f,1.52f,1.06f,-7,Color.white);
                for (int i=0;i<4;i++)
                {
                    float x = (i<2?-1:1)*(i%2==0?4.8f:6.25f);
                    float y = i<2?4.62f:-4.62f;
                    var ink = deep ? new Color(.58f,.78f,1,.8f) : new Color(1,.7f,.28f,.72f);
                    Layer("Aura rúnica",halo,x,y,1.65f,1.1f,-8,ink*.55f);
                    Stroke(x,y,x,y+.26f,ink);
                    Stroke(x,y,x,y-.22f,ink);
                    float sign = i%2==0 ? 1 : -1;
                    Stroke(x,y+.05f,x+.14f,y+.20f*sign,ink);
                    Stroke(x,y+.05f,x-.14f,y+.20f*sign,ink);
                }
            }
            for (int i=0;i<veils.Length;i++)
                veils[i] = Layer("Bruma",mist,0,0,8,2.7f,-5,deep ?
                    new Color(.47f,.67f,1,.24f) : new Color(.9f,.72f,.55f,.16f));
            for (int i=0;i<sparks.Length;i++)
                sparks[i] = Layer("Mota",halo,0,0,.135f,.19f,1,Color.white);
            Update();
        }
        void Stroke(float x,float y,float u,float v,Color tint)
        {
            var line = PrototypeVisuals.NewLine("Runa",transform,tint,.036f);
            line.useWorldSpace = false; line.sortingOrder = -6;
            line.positionCount = 2;
            line.SetPosition(0,new Vector3(x,y)); line.SetPosition(1,new Vector3(u,v));
        }
        void Update()
        {
            float t = Time.time+phase;
            for (int i=0;i<4;i++)
            {
                float p = t+i*3.71f;
                float flicker = .5f+.31f*Mathf.Sin(11*p)+.19f*Mathf.Sin(23*p);
                fires[i].sprite = FlameArt.Frame(deep ? FlameArt.Hue.Ice : FlameArt.Hue.Amber,p);
                fires[i].transform.localScale = new Vector3(.19f+.08f*flicker,.24f,1);
                lights[i].color = deep ? new Color(.15f,.59f,1,.31f+.16f*flicker) :
                    new Color(1,.43f,.08f,.27f+.17f*flicker);
            }
            for (int i=0;i<veils.Length;i++)
                veils[i].transform.localPosition = new Vector3((i%3-1)*5.45f+1.12f*Mathf.Sin(t*.24f+i*4),
                    (i<3?-1:1)*(3.76f+.38f*Mathf.Cos(t*.31f+i)));
            for (int i=0;i<sparks.Length;i++)
            {
                float f = Mathf.Repeat(t*(.14f+i%4*.018f)+i*.618f,1);
                float x = (i%2==0?-1:1)*(8.98f-f*(1.3f+i%6)+.27f*Mathf.Sin(t+i));
                float y = (i%4<2?-1.53f:1.53f)+f*3.1f;
                sparks[i].transform.localPosition = new Vector3(x,y);
                float a = Mathf.Sin(f*Mathf.PI);
                sparks[i].color = deep ? new Color(.53f,.9f,1,a) : new Color(1,.65f,.17f,a);
            }
        }
    }
}
