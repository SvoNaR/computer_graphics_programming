using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class BoxQuads
    {
        public static void EmitSolidQuads(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            Gl.glNormal3f(0, 0, -1);
            Gl.glVertex3f(x0, y0, z0);
            Gl.glVertex3f(x1, y0, z0);
            Gl.glVertex3f(x1, y1, z0);
            Gl.glVertex3f(x0, y1, z0);
            Gl.glNormal3f(0, 0, 1);
            Gl.glVertex3f(x0, y0, z1);
            Gl.glVertex3f(x1, y0, z1);
            Gl.glVertex3f(x1, y1, z1);
            Gl.glVertex3f(x0, y1, z1);
            Gl.glNormal3f(-1, 0, 0);
            Gl.glVertex3f(x0, y0, z0);
            Gl.glVertex3f(x0, y0, z1);
            Gl.glVertex3f(x0, y1, z1);
            Gl.glVertex3f(x0, y1, z0);
            Gl.glNormal3f(1, 0, 0);
            Gl.glVertex3f(x1, y0, z0);
            Gl.glVertex3f(x1, y1, z0);
            Gl.glVertex3f(x1, y1, z1);
            Gl.glVertex3f(x1, y0, z1);
            Gl.glNormal3f(0, -1, 0);
            Gl.glVertex3f(x0, y0, z0);
            Gl.glVertex3f(x0, y0, z1);
            Gl.glVertex3f(x1, y0, z1);
            Gl.glVertex3f(x1, y0, z0);
            Gl.glNormal3f(0, 1, 0);
            Gl.glVertex3f(x0, y1, z0);
            Gl.glVertex3f(x1, y1, z0);
            Gl.glVertex3f(x1, y1, z1);
            Gl.glVertex3f(x0, y1, z1);
        }

        public static void EmitSolidQuadsTextured(float x0, float y0, float z0, float x1, float y1, float z1, float tile, float uvWorldScale = 1f)
        {
            float inv = 1f / Math.Max(1e-4f, tile);
            float s = uvWorldScale;
            Gl.glNormal3f(0, 0, -1);
            Gl.glTexCoord2f(x0 * s * inv, y0 * s * inv);
            Gl.glVertex3f(x0, y0, z0);
            Gl.glTexCoord2f(x1 * s * inv, y0 * s * inv);
            Gl.glVertex3f(x1, y0, z0);
            Gl.glTexCoord2f(x1 * s * inv, y1 * s * inv);
            Gl.glVertex3f(x1, y1, z0);
            Gl.glTexCoord2f(x0 * s * inv, y1 * s * inv);
            Gl.glVertex3f(x0, y1, z0);
            Gl.glNormal3f(0, 0, 1);
            Gl.glTexCoord2f(x0 * s * inv, y0 * s * inv);
            Gl.glVertex3f(x0, y0, z1);
            Gl.glTexCoord2f(x1 * s * inv, y0 * s * inv);
            Gl.glVertex3f(x1, y0, z1);
            Gl.glTexCoord2f(x1 * s * inv, y1 * s * inv);
            Gl.glVertex3f(x1, y1, z1);
            Gl.glTexCoord2f(x0 * s * inv, y1 * s * inv);
            Gl.glVertex3f(x0, y1, z1);
            Gl.glNormal3f(-1, 0, 0);
            Gl.glTexCoord2f(z0 * s * inv, y0 * s * inv);
            Gl.glVertex3f(x0, y0, z0);
            Gl.glTexCoord2f(z1 * s * inv, y0 * s * inv);
            Gl.glVertex3f(x0, y0, z1);
            Gl.glTexCoord2f(z1 * s * inv, y1 * s * inv);
            Gl.glVertex3f(x0, y1, z1);
            Gl.glTexCoord2f(z0 * s * inv, y1 * s * inv);
            Gl.glVertex3f(x0, y1, z0);
            Gl.glNormal3f(1, 0, 0);
            Gl.glTexCoord2f(z0 * s * inv, y0 * s * inv);
            Gl.glVertex3f(x1, y0, z0);
            Gl.glTexCoord2f(z0 * s * inv, y1 * s * inv);
            Gl.glVertex3f(x1, y1, z0);
            Gl.glTexCoord2f(z1 * s * inv, y1 * s * inv);
            Gl.glVertex3f(x1, y1, z1);
            Gl.glTexCoord2f(z1 * s * inv, y0 * s * inv);
            Gl.glVertex3f(x1, y0, z1);
            Gl.glNormal3f(0, -1, 0);
            Gl.glTexCoord2f(x0 * s * inv, z0 * s * inv);
            Gl.glVertex3f(x0, y0, z0);
            Gl.glTexCoord2f(x0 * s * inv, z1 * s * inv);
            Gl.glVertex3f(x0, y0, z1);
            Gl.glTexCoord2f(x1 * s * inv, z1 * s * inv);
            Gl.glVertex3f(x1, y0, z1);
            Gl.glTexCoord2f(x1 * s * inv, z0 * s * inv);
            Gl.glVertex3f(x1, y0, z0);
            Gl.glNormal3f(0, 1, 0);
            Gl.glTexCoord2f(x0 * s * inv, z0 * s * inv);
            Gl.glVertex3f(x0, y1, z0);
            Gl.glTexCoord2f(x1 * s * inv, z0 * s * inv);
            Gl.glVertex3f(x1, y1, z0);
            Gl.glTexCoord2f(x1 * s * inv, z1 * s * inv);
            Gl.glVertex3f(x1, y1, z1);
            Gl.glTexCoord2f(x0 * s * inv, z1 * s * inv);
            Gl.glVertex3f(x0, y1, z1);
        }
    }
}