using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class GroundObject
    {
        private const int Grid = 36;

        public static void Draw(float half)
        {
            DrawBasePlane(half);
        }

        private static void DrawBasePlane(float half)
        {
            float step = (2f * half) / Grid;
            const float grassTile = 3.2f;
            bool grassTex = Textures.Grass >= 0;
            if (grassTex)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Grass);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
            }

            Palette.GlColorSandBg();
            for (int i = 0; i < Grid; i++)
            {
                for (int j = 0; j < Grid; j++)
                {
                    float x0 = -half + i * step, x1 = x0 + step;
                    float z0 = -half + j * step, z1 = z0 + step;
                    float h00 = HeightAt(x0, z0, half);
                    float h10 = HeightAt(x1, z0, half);
                    float h11 = HeightAt(x1, z1, half);
                    float h01 = HeightAt(x0, z1, half);
                    Gl.glBegin(Gl.GL_QUADS);
                    NormalFromQuad(x0, h00, z0, x1, h10, z0, x1, h11, z1);
                    if (grassTex)
                    {
                        Gl.glTexCoord2f(x0 / grassTile, z0 / grassTile);
                        Gl.glVertex3f(x0, h00, z0);
                        Gl.glTexCoord2f(x1 / grassTile, z0 / grassTile);
                        Gl.glVertex3f(x1, h10, z0);
                        Gl.glTexCoord2f(x1 / grassTile, z1 / grassTile);
                        Gl.glVertex3f(x1, h11, z1);
                        Gl.glTexCoord2f(x0 / grassTile, z1 / grassTile);
                        Gl.glVertex3f(x0, h01, z1);
                    }
                    else
                    {
                        Gl.glVertex3f(x0, h00, z0);
                        Gl.glVertex3f(x1, h10, z0);
                        Gl.glVertex3f(x1, h11, z1);
                        Gl.glVertex3f(x0, h01, z1);
                    }

                    Gl.glEnd();
                }
            }

            if (grassTex)
                Gl.glDisable(Gl.GL_TEXTURE_2D);

            float border = 1.4f;
            bool sandTex = Textures.Sand >= 0;
            if (sandTex)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Sand);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
            }

            Palette.GlColorLightOchre();
            const float sandTile = 2.8f;
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glNormal3f(0, 1, 0);
            if (sandTex)
            {
                float xMin = -half - border, xMax = half + border;
                float zMin = -half - border, zMax = half + border;
                Gl.glTexCoord2f(xMin / sandTile, zMin / sandTile);
                Gl.glVertex3f(xMin, 0.008f, zMin);
                Gl.glTexCoord2f(xMax / sandTile, zMin / sandTile);
                Gl.glVertex3f(xMax, 0.008f, zMin);
                Gl.glTexCoord2f(xMax / sandTile, zMax / sandTile);
                Gl.glVertex3f(xMax, 0.008f, zMax);
                Gl.glTexCoord2f(xMin / sandTile, zMax / sandTile);
                Gl.glVertex3f(xMin, 0.008f, zMax);
            }
            else
            {
                Gl.glVertex3f(-half - border, 0.008f, -half - border);
                Gl.glVertex3f(half + border, 0.008f, -half - border);
                Gl.glVertex3f(half + border, 0.008f, half + border);
                Gl.glVertex3f(-half - border, 0.008f, half + border);
            }

            Gl.glEnd();
            if (sandTex)
                Gl.glDisable(Gl.GL_TEXTURE_2D);
        }

        public static float SampleTerrainHeight(float x, float z, float half) => HeightAt(x, z, half);

        private static float HeightAt(float x, float z, float half)
        {
            float nx = x / half;
            float nz = z / half;
            float h = 0.018f * (float)Math.Sin(nx * 4.2f + nz * 2.1f);
            h += 0.012f * (float)Math.Sin(-nx * 2.3f + nz * 5f);
            h += 0.008f * (float)Math.Sin((x + 3f) * 0.35f + (z - 2f) * 0.28f);
            return Math.Max(0.012f, 0.035f + h);
        }

        private static void NormalFromQuad(float x0, float y0, float z0, float x1, float y1, float z1, float x2, float y2, float z2)
        {
            float ax = x1 - x0, ay = y1 - y0, az = z1 - z0;
            float bx = x2 - x0, by = y2 - y0, bz = z2 - z0;
            float nx = ay * bz - az * by;
            float ny = az * bx - ax * bz;
            float nz = ax * by - ay * bx;
            float len = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
            if (len > 1e-5f)
            {
                nx /= len;
                ny /= len;
                nz /= len;
            }

            Gl.glNormal3f(nx, ny, nz);
        }
    }
}