using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class GrassTuftsObject
    {
        private static readonly float[, ] TuftBaseXZ =
        {
            {
                -8.2f,
                1.1f
            },
            {
                -10.5f,
                -3f
            },
            {
                4.2f,
                5.8f
            },
            {
                7.1f,
                3.2f
            },
            {
                -3.5f,
                8.5f
            },
            {
                9.5f,
                -2.1f
            },
            {
                -14f,
                6f
            },
            {
                2.4f,
                -7.5f
            },
            {
                -6f,
                -9f
            },
            {
                11f,
                6.5f
            },
            {
                -1.2f,
                11f
            },
            {
                5.5f,
                -11f
            },
            {
                -18f,
                -4f
            },
            {
                14f,
                -8f
            },
            {
                -11f,
                12f
            }
        };
        public static int TuftCount => TuftBaseXZ.GetLength(0);

        public static void GetTuftBase(int index, out float x, out float z)
        {
            x = TuftBaseXZ[index, 0] * 0.92f;
            z = TuftBaseXZ[index, 1] * 0.92f;
        }

        public static void Draw(float swayPhase)
        {
            float ms = Layout3D.MeshScale;
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            for (int i = 0; i < TuftBaseXZ.GetLength(0); i++)
            {
                float x = TuftBaseXZ[i, 0] * 0.92f;
                float z = TuftBaseXZ[i, 1] * 0.92f;
                float s = 0.04f * (float)Math.Sin(swayPhase * 1.3f + i * 0.7f);
                DrawTuft(x, z, s, 4 + (i % 4), ms);
            }

            Gl.glDisable(Gl.GL_BLEND);
            Gl.glEnable(Gl.GL_LIGHTING);
        }

        private static void DrawTuft(float x, float z, float sway, int blades, float ms)
        {
            float y = 0.04f * ms;
            float g = Palette.DarkOchreG * 0.85f;
            float r = Palette.BaseOchreR * 0.55f;
            float b = Palette.BaseOchreB * 0.42f;
            Gl.glBegin(Gl.GL_TRIANGLES);
            for (int bld = 0; bld < blades; bld++)
            {
                float a = (float)(bld * 0.9 + x * 0.05);
                float lean = sway + bld * 0.02f;
                float x0 = x + lean;
                float z0 = z;
                float h = (0.18f + (bld % 3) * 0.05f) * ms;
                float w = 0.03f * ms;
                Gl.glColor4f(r, g, b, 0.88f);
                Gl.glVertex3f(x0, y, z0);
                Gl.glVertex3f(x0 + w * (float)Math.Cos(a), y + h, z0 + w * (float)Math.Sin(a));
                Gl.glVertex3f(x0 - w * (float)Math.Cos(a), y + h * 0.92f, z0 - w * (float)Math.Sin(a));
            }

            Gl.glEnd();
        }
    }
}