using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class BallObject
    {
        private static readonly float[] MeridianY =
        {
            0f,
            0.4f,
            0.8f,
            1f,
            1.2f,
            1.6f,
            2f
        };
        private static readonly float[] MeridianR = BuildSphereMeridianR(MeridianY);
        private static float[] BuildSphereMeridianR(float[] yKnots)
        {
            var r = new float[yKnots.Length];
            for (int i = 0; i < yKnots.Length; i++)
            {
                float y = yKnots[i];
                float c = y - 1f;
                r[i] = (float)Math.Sqrt(Math.Max(0f, 1f - c * c));
            }

            return r;
        }

        public static void Draw(float x, float z, float radius, float squashY, float bulgeXZ)
        {
            squashY = Math.Max(0.38f, squashY);
            bulgeXZ = Math.Max(0.75f, Math.Min(1.45f, bulgeXZ));
            Gl.glPushMatrix();
            Gl.glTranslatef(x, radius * squashY, z);
            Gl.glScalef(bulgeXZ, squashY, bulgeXZ);
            Gl.glTranslatef(0f, -radius, 0f);
            Gl.glColor3f(Palette.DarkOchreR * 1.05f, Palette.DarkOchreG * 0.95f, Palette.BaseOchreB * 0.9f);
            LatheMesh.DrawQuadStripMesh(MeridianR, MeridianY, 28, 36, radius);
            Gl.glPopMatrix();
        }
    }
}