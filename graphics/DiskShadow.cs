using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class DiskShadow
    {
        private const float AboveTerrain = 0.005f;
        private static readonly float BrownR = Palette.DeepBrownR * 0.34f;
        private static readonly float BrownG = Palette.DeepBrownG * 0.30f;
        private static readonly float BrownB = Palette.DeepBrownB * 0.26f;
        private static float YConform(float x, float z, float groundHalf) =>
            GroundObject.SampleTerrainHeight(x, z, groundHalf) + AboveTerrain;
        public static void ProjectToGround(float objX, float objY, float objZ, float sunX, float sunY, float sunZ, float groundY, out float gx, out float gz)
        {
            float dy = objY - sunY;
            if (Math.Abs(dy) < 1e-3f)
            {
                gx = objX;
                gz = objZ;
                return;
            }

            float t = (groundY - sunY) / dy;
            gx = sunX + t * (objX - sunX);
            gz = sunZ + t * (objZ - sunZ);
        }

        public static void DrawDisk(float x, float z, float radius, float sunX, float sunY, float sunZ, float alpha, int segments, float groundHalf, float? tintR = null, float? tintG = null, float? tintB = null, bool contactUnderFoot = false)
        {
            float tr = tintR ?? BrownR;
            float tg = tintG ?? BrownG;
            float tb = tintB ?? BrownB;
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glDepthMask(Gl.GL_FALSE);
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glColor4f(tr, tg, tb, alpha);
            if (contactUnderFoot)
            {
                Gl.glVertex3f(x, YConform(x, z, groundHalf), z);
                for (int i = 0; i <= segments; i++)
                {
                    float a = (float)(i * Math.PI * 2.0 / segments);
                    float vx = x + radius * (float)Math.Cos(a);
                    float vz = z + radius * (float)Math.Sin(a);
                    Gl.glVertex3f(vx, YConform(vx, vz, groundHalf), vz);
                }
            }
            else
            {
                float hLen = (float)Math.Sqrt(sunX * sunX + sunZ * sunZ);
                float sdx = hLen > 0.08f ? -sunX / hLen : 0f;
                float sdz = hLen > 0.08f ? -sunZ / hLen : 1f;
                float px = -sdz;
                float pz = sdx;
                float elev = Math.Max(0f, Math.Min(1f, (sunY + 8f) / 52f));
                float stretch = radius * (0.52f + (1f - elev) * 1.08f);
                float minor = radius * (0.36f + elev * 0.24f);
                float skew = 0.26f + (1f - elev) * 0.06f;
                float cx = x + sdx * stretch * skew;
                float cz = z + sdz * stretch * skew;
                Gl.glVertex3f(cx, YConform(cx, cz, groundHalf), cz);
                for (int i = 0; i <= segments; i++)
                {
                    float a = (float)(i * Math.PI * 2.0 / segments);
                    float c = (float)Math.Cos(a);
                    float s = (float)Math.Sin(a);
                    float vx = cx + c * stretch * sdx + s * minor * px;
                    float vz = cz + c * stretch * sdz + s * minor * pz;
                    Gl.glVertex3f(vx, YConform(vx, vz, groundHalf), vz);
                }
            }

            Gl.glEnd();
            Gl.glDepthMask(Gl.GL_TRUE);
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glEnable(Gl.GL_LIGHTING);
        }

        public static void DrawDiskLayered(float x, float z, float baseRadius, float sunX, float sunY, float sunZ, float groundHalf, bool contactUnderFoot = false)
        {
            DrawDisk(x, z, baseRadius * 1.28f, sunX, sunY, sunZ, alpha: 0.26f, segments: 40, groundHalf, contactUnderFoot: contactUnderFoot);
            DrawDisk(x, z, baseRadius * 0.88f, sunX, sunY, sunZ, alpha: 0.40f, segments: 40, groundHalf, contactUnderFoot: contactUnderFoot);
            DrawDisk(x, z, baseRadius * 0.5f, sunX, sunY, sunZ, alpha: 0.56f, segments: 36, groundHalf, contactUnderFoot: contactUnderFoot);
        }

        public static void DrawDiskProjected(float objX, float objY, float objZ, float groundRefY, float radius, float sunX, float sunY, float sunZ, float alpha, int segments, float groundHalf)
        {
            ProjectToGround(objX, objY, objZ, sunX, sunY, sunZ, groundRefY, out float gx, out float gz);
            DrawDisk(gx, gz, radius, sunX, sunY, sunZ, alpha, segments, groundHalf);
        }

        public static void DrawDiskLayeredProjected(float objX, float objY, float objZ, float groundRefY, float baseRadius, float sunX, float sunY, float sunZ, float groundHalf)
        {
            ProjectToGround(objX, objY, objZ, sunX, sunY, sunZ, groundRefY, out float gx, out float gz);
            DrawDiskLayered(gx, gz, baseRadius, sunX, sunY, sunZ, groundHalf);
        }
    }
}