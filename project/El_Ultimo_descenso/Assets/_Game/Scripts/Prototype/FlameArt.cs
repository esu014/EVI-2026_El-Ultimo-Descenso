using UnityEngine;

namespace ElUltimoDescenso
{
    // One shared strip per palette. The pivot stays on the damaging tip, never on the wake.
    internal static class FlameArt
    {
        internal enum Hue { Amber, Ice, Violet }
        const int Frames = 8, Width = 96, Height = 48;
        static readonly Sprite[,] flames = new Sprite[3,Frames];
        internal static Sprite Frame(Hue hue, float time)
        {
            int row = (int)hue;
            int frame = Mathf.FloorToInt(time * 20) & (Frames-1);
            if (flames[row,frame] == null) Bake(row);
            return flames[row,frame];
        }

        static void Bake(int row)
        {
            Color edge = row == 0 ? new Color(1,.18f,.015f) :
                row == 1 ? new Color(.02f,.42f,1) : new Color(.84f,.03f,.64f);
            Color mid = row == 0 ? new Color(1,.76f,.05f) :
                row == 1 ? new Color(.15f,.99f,1) : new Color(1,.42f,.93f);
            var sheet = new Texture2D(Width,Height*Frames,TextureFormat.RGBA32,false)
                { wrapMode = TextureWrapMode.Clamp, name = "Lenguas de fuego" };
            var pixels = new Color32[Width*Height*Frames];
            for (int k=0;k<Frames;k++)
            {
                float phase = k*Mathf.PI*2/Frames;
                for (int x=0;x<Width;x++)
                {
                    float d = (74-x)/58f;
                    float trail = Mathf.Max(0,d);
                    float wave = Mathf.Sin(10*d-phase);
                    float center = trail*(5*wave+2*Mathf.Sin(17*d-phase*2));
                    float half = d<0 ? 10+74-x : 10*(1-d)+1.4f*wave;
                    for (int y=0;y<Height;y++)
                    {
                        float v = y-23.5f;
                        float fire = half-Mathf.Abs(v-center);
                        // Two shorter tapered tongues separate from the spine.
                        if (d>0)
                        {
                            fire = Mathf.Max(fire, 6-8*d-Mathf.Abs(v-5-12*d-2*wave));
                            fire = Mathf.Max(fire, 5-6*d-Mathf.Abs(v+6+9*d+2*wave));
                        }
                        float glow = Mathf.Clamp01(1-Mathf.Sqrt(v*v+Mathf.Pow((x-70)*.84f,2))/23);
                        Color color = Color.Lerp(edge,mid,fire*.42f);
                        color = Color.Lerp(color,Color.white,(fire-3.4f)*.23f);
                        color.a = Mathf.Max(glow*glow*.84f,Mathf.Clamp01(fire+1)*Mathf.Clamp01(1.7f-trail));
                        pixels[(k*Height+y)*Width+x] = color;
                    }
                }
            }
            sheet.SetPixels32(pixels);
            sheet.Apply(false,true);
            for (int k=0;k<Frames;k++)
                flames[row,k] = Sprite.Create(sheet,new Rect(0,k*Height,Width,Height),
                    new Vector2(74f/Width,.5f),20,0,SpriteMeshType.FullRect);
        }
    }
}
