using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class SandboxToolsObject
    {
        public static void Draw(float bucketX, float bucketY, float bucketZ, float bucketTiltDeg)
        {
            float m = Layout3D.MeshScale;
            Gl.glPushMatrix();
            Gl.glTranslatef(bucketX, 0f, bucketZ);
            Gl.glScalef(m, m, m);
            Gl.glTranslatef(-bucketX, 0f, -bucketZ);
            Gl.glTranslatef(bucketX, bucketY, bucketZ);
            Gl.glRotatef(bucketTiltDeg, 1f, 0f, 0.35f);
            Palette.GlColorBucketViolet();
            Meshes.DrawFrustumY(0f, 0.22f, 0f, 0f, 0.16f, 0.22f, 16);
            Palette.GlColorBucketVioletDeep();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0, -1, 0);
            Gl.glVertex3f(0f, 0f, 0f);
            int n = 16;
            for (int i = n; i >= 0; i--)
            {
                float a = (float)(i * 2 * Math.PI / n);
                Gl.glVertex3f(0.16f * (float)Math.Cos(a), 0.02f, 0.16f * (float)Math.Sin(a));
            }

            Gl.glEnd();
            DrawBucketSemicircularHandle(0.22f, 0.22f);
            Gl.glPopMatrix();
        }

        private static void DrawBucketSemicircularHandle(float rimY, float rimR)
        {
            const int seg = 28;
            const float halfW = 0.013f;
            Palette.GlColorBucketVioletDeep();
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= seg; i++)
            {
                float t = (float)(Math.PI * i / seg);
                float nx = (float)Math.Cos(t);
                float ny = (float)Math.Sin(t);
                float x = rimR * nx;
                float y = rimY + rimR * ny;
                Gl.glNormal3f(nx, ny, 0f);
                Gl.glVertex3f(x, y, halfW);
                Gl.glVertex3f(x, y, -halfW);
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= seg; i++)
            {
                float t = (float)(Math.PI * i / seg);
                float nx = (float)Math.Cos(t);
                float ny = (float)Math.Sin(t);
                float x = rimR * nx;
                float y = rimY + rimR * ny;
                Gl.glNormal3f(-nx, -ny, 0f);
                Gl.glVertex3f(x, y, -halfW);
                Gl.glVertex3f(x, y, halfW);
            }

            Gl.glEnd();
        }
    }
}