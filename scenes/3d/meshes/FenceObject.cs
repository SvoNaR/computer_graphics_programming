using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class FenceObject
    {
        private static readonly float[] StumpX;
        private static readonly float[] StumpZ;
        private static readonly float[] StumpH;
        private static readonly float[] StumpR;
        static FenceObject()
        {
            var xs = new System.Collections.Generic.List<float>();
            var zs = new System.Collections.Generic.List<float>();
            var hs = new System.Collections.Generic.List<float>();
            var rs = new System.Collections.Generic.List<float>();
            float half = Layout3D.GroundHalf;
            float m = Layout3D.MeshScale;
            for (int i = 0; i <= 9; i++)
            {
                float t = i / 9f;
                float u0 = Hash01(i, 11);
                float u1 = Hash01(i, 12);
                float u2 = Hash01(i, 13);
                float u3 = Hash01(i, 14);
                float u4 = Hash01(i, 15);
                float u5 = Hash01(i, 16);
                float ang = (float)(Math.PI * 0.62 + t * Math.PI * 0.19 + (u0 - 0.5f) * 0.48);
                float rad = half - 1.05f - t * 0.32f + (u1 - 0.5f) * 0.88f;
                xs.Add((float)Math.Cos(ang) * rad - 1.2f + (u2 - 0.5f) * 1.05f);
                zs.Add((float)Math.Sin(ang) * rad + 1.4f + (u3 - 0.5f) * 0.9f);
                hs.Add((0.28f + u4 * 0.36f) * m);
                rs.Add((0.095f + u5 * 0.12f) * m);
            }

            for (int i = 0; i <= 12; i++)
            {
                float t = i / 12f;
                float x = -half + 2.2f + t * (2f * half - 5f);
                xs.Add(x);
                zs.Add(-half + 0.35f);
                hs.Add((0.38f + (i % 5) * 0.05f) * m);
                rs.Add((0.14f + (i % 3) * 0.025f) * m);
            }

            StumpX = xs.ToArray();
            StumpZ = zs.ToArray();
            StumpH = hs.ToArray();
            StumpR = rs.ToArray();
        }

        private static float Hash01(int i, int salt)
        {
            double v = Math.Sin(i * 127.1 + salt * 311.7 + 3.7) * 43758.5453123;
            return (float)(v - Math.Floor(v));
        }

        public static void Draw()
        {
            for (int i = 0; i < StumpX.Length; i++)
                DrawStump(StumpX[i], StumpZ[i], StumpH[i], StumpR[i]);
        }

        private static void DrawStump(float x, float z, float h, float r)
        {
            Palette.GlColorDarkOchre();
            if (Textures.Wood >= 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Wood);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
                Meshes.DrawCylinderYSideTextured(0.04f, h, x, z, r, 14, uRepeat: 2.2f, vScale: Math.Max(0.15f, h * 1.2f));
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }
            else
                Meshes.DrawCylinderY(0.04f, h, x, z, r, 14);

            Palette.GlColorLightOchre();
            Meshes.DrawCylinderY(h + 0.001f, h + 0.04f, x, z, r * 1.02f, 14);
            Palette.GlColorBaseOchre();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0, 1, 0);
            Gl.glVertex3f(x, h + 0.042f, z);
            int n = 14;
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                float cr = r * 0.88f;
                Gl.glVertex3f(x + cr * (float)Math.Cos(a), h + 0.042f, z + cr * (float)Math.Sin(a));
            }

            Gl.glEnd();
        }

        public static void ForEachStump(Action<float, float> onStump)
        {
            for (int i = 0; i < StumpX.Length; i++)
                onStump(StumpX[i], StumpZ[i]);
        }

        public static bool PushStumpCollisions(ref float px, ref float pz, float pr)
        {
            float ox = px, oz = pz;
            for (int i = 0; i < StumpX.Length; i++)
                CollideXZ.PushCircle(StumpX[i], StumpZ[i], StumpR[i], ref px, ref pz, pr);
            return Math.Abs(px - ox) + Math.Abs(pz - oz) > 1e-5f;
        }
    }
}