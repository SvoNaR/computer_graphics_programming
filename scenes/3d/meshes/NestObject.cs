using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class NestObject
    {
        private const float MajorR = 0.29f;
        private const float MinorR = 0.07f;
        public static void Draw(float worldX, float worldY, float worldZ, float flutterPhase)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(worldX, worldY, worldZ);
            Gl.glRotatef(11f, 0f, 1f, 0f);
            Gl.glRotatef(4f + 1.2f * (float)Math.Sin(flutterPhase * 1.1f), 1f, 0f, 0f);
            float holeR = MajorR - MinorR * 0.9f;
            DrawOuterSeal(holeR);
            DrawBowl(holeR);
            DrawMainTorus();
            DrawInnerTorusRing();
            DrawRimLumps(flutterPhase);
            Gl.glPopMatrix();
        }

        private static void DrawOuterSeal(float holeR)
        {
            float yUnder = -MinorR * 1.35f - 0.018f;
            Gl.glColor3f(Palette.DarkOchreR * 0.9f, Palette.DarkOchreG * 0.88f, Palette.DarkOchreB * 0.82f);
            Gl.glNormal3f(0f, -1f, 0f);
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glVertex3f(0f, yUnder, 0f);
            const int n = 26;
            for (int i = n; i >= 0; i--)
            {
                float a = (float)(i * 2 * Math.PI / n);
                Gl.glVertex3f(holeR * 1.06f * (float)Math.Cos(a), yUnder, holeR * 1.06f * (float)Math.Sin(a));
            }

            Gl.glEnd();
        }

        private static void DrawBowl(float holeR)
        {
            float yLo = -MinorR * 1.2f;
            float yHi = -MinorR * 0.15f;
            float rBot = 0.07f;
            float rTop = holeR * 0.94f;
            Gl.glColor3f(Palette.DeepBrownR * 0.82f, Palette.DeepBrownG * 0.8f, Palette.DeepBrownB * 0.74f);
            Meshes.DrawFrustumY(yLo, yHi, 0f, 0f, rBot, rTop, 18);
        }

        private static void DrawMainTorus()
        {
            Palette.GlColorDeepBrown();
            Meshes.DrawTorusXZ(0f, 0f, 0f, MajorR, MinorR, 22, 12);
        }

        private static void DrawInnerTorusRing()
        {
            Gl.glColor3f(Palette.BaseOchreR * 0.55f, Palette.BaseOchreG * 0.5f, Palette.BaseOchreB * 0.42f);
            Meshes.DrawTorusXZ(0f, -MinorR * 0.35f, 0f, MajorR * 0.91f, MinorR * 0.42f, 16, 8);
        }

        private static void DrawRimLumps(float flutterPhase)
        {
            float g = 2.39996322972865332f;
            int count = 9;
            float ro = MajorR + MinorR * 0.72f;
            for (int i = 0; i < count; i++)
            {
                float u = (i * g + flutterPhase * 0.08f) % (float)(Math.PI * 2.0);
                float oy = MinorR * (0.25f + (i % 4) * 0.07f) + 0.015f * (float)Math.Sin(flutterPhase * 1.3f + i);
                float rad = 0.026f + (i % 3) * 0.01f;
                float ox = ro * (float)Math.Cos(u);
                float oz = ro * (float)Math.Sin(u);
                float br = Palette.DeepBrownR * (0.75f + (i % 3) * 0.06f);
                float bg = Palette.DeepBrownG * (0.72f + (i % 3) * 0.05f);
                float bb = Palette.DeepBrownB * (0.65f + (i % 3) * 0.05f);
                if ((i & 1) == 0)
                {
                    br = Palette.DarkOchreR * 0.92f;
                    bg = Palette.DarkOchreG * 0.9f;
                    bb = Palette.DarkOchreB * 0.85f;
                }

                Gl.glColor3f(br, bg, bb);
                Meshes.DrawSphereLow(ox, oy, oz, rad, 7, 7);
            }
        }
    }
}