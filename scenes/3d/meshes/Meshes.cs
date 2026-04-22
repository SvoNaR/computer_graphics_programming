using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class Meshes
    {
        public static void DrawSphereLow(float cx, float cy, float cz, float r, int lat, int lon)
        {
            for (int i = 0; i < lat; i++)
            {
                float t0 = (float)(i * Math.PI / lat);
                float t1 = (float)((i + 1) * Math.PI / lat);
                Gl.glBegin(Gl.GL_QUAD_STRIP);
                for (int j = 0; j <= lon; j++)
                {
                    float p = (float)(j * 2 * Math.PI / lon);
                    for (int k = 0; k < 2; k++)
                    {
                        float t = k == 0 ? t0 : t1;
                        float st = (float)Math.Sin(t);
                        float nx = st * (float)Math.Cos(p);
                        float ny = (float)Math.Cos(t);
                        float nz = st * (float)Math.Sin(p);
                        Gl.glNormal3f(nx, ny, nz);
                        Gl.glVertex3f(cx + r * nx, cy + r * ny, cz + r * nz);
                    }
                }

                Gl.glEnd();
            }
        }

        public static void DrawCylinderY(float y0, float y1, float cx, float cz, float r, int n)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, 0f, cz);
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                float nx = (float)Math.Cos(a);
                float nz = (float)Math.Sin(a);
                Gl.glNormal3f(nx, 0f, nz);
                Gl.glVertex3f(r * nx, y0, r * nz);
                Gl.glVertex3f(r * nx, y1, r * nz);
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0, -1, 0);
            Gl.glVertex3f(0f, y0, 0f);
            for (int i = n; i >= 0; i--)
            {
                float a = (float)(i * 2 * Math.PI / n);
                Gl.glVertex3f(r * (float)Math.Cos(a), y0, r * (float)Math.Sin(a));
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0, 1, 0);
            Gl.glVertex3f(0f, y1, 0f);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                Gl.glVertex3f(r * (float)Math.Cos(a), y1, r * (float)Math.Sin(a));
            }

            Gl.glEnd();
            Gl.glPopMatrix();
        }

        public static void DrawCylinderYSideTextured(float y0, float y1, float cx, float cz, float r, int n, float uRepeat, float vScale)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, 0f, cz);
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                float nx = (float)Math.Cos(a);
                float nz = (float)Math.Sin(a);
                float u = (i / (float)n) * uRepeat;
                Gl.glNormal3f(nx, 0f, nz);
                Gl.glTexCoord2f(u, y0 / vScale);
                Gl.glVertex3f(r * nx, y0, r * nz);
                Gl.glTexCoord2f(u, y1 / vScale);
                Gl.glVertex3f(r * nx, y1, r * nz);
            }

            Gl.glEnd();
            Gl.glPopMatrix();
        }

        public static void DrawCylinderYCaps(float y0, float y1, float cx, float cz, float r, int n)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, 0f, cz);
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0, -1, 0);
            Gl.glVertex3f(0f, y0, 0f);
            for (int i = n; i >= 0; i--)
            {
                float a = (float)(i * 2 * Math.PI / n);
                Gl.glVertex3f(r * (float)Math.Cos(a), y0, r * (float)Math.Sin(a));
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0, 1, 0);
            Gl.glVertex3f(0f, y1, 0f);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                Gl.glVertex3f(r * (float)Math.Cos(a), y1, r * (float)Math.Sin(a));
            }

            Gl.glEnd();
            Gl.glPopMatrix();
        }

        public static void DrawSphereLowTextured(float cx, float cy, float cz, float r, int lat, int lon, float uStretch, float vStretch)
        {
            for (int i = 0; i < lat; i++)
            {
                float t0 = (float)(i * Math.PI / lat);
                float t1 = (float)((i + 1) * Math.PI / lat);
                Gl.glBegin(Gl.GL_QUAD_STRIP);
                for (int j = 0; j <= lon; j++)
                {
                    float p = (float)(j * 2 * Math.PI / lon);
                    for (int k = 0; k < 2; k++)
                    {
                        float t = k == 0 ? t0 : t1;
                        float st = (float)Math.Sin(t);
                        float nx = st * (float)Math.Cos(p);
                        float ny = (float)Math.Cos(t);
                        float nz = st * (float)Math.Sin(p);
                        Gl.glNormal3f(nx, ny, nz);
                        float u = (float)(Math.Atan2(nx, nz) / (2 * Math.PI) + 0.5) * uStretch;
                        float v = (ny * 0.5f + 0.5f) * vStretch;
                        Gl.glTexCoord2f(u, v);
                        Gl.glVertex3f(cx + r * nx, cy + r * ny, cz + r * nz);
                    }
                }

                Gl.glEnd();
            }
        }

        public static void DrawCapsuleY(float yLo, float yHi, float cx, float cz, float r, int n)
        {
            float span = yHi - yLo;
            if (span < r * 2f - 1e-4f)
            {
                float mid = (yLo + yHi) * 0.5f;
                DrawSphereLow(cx, mid, cz, Math.Max(r, span * 0.5f), 10, 10);
                return;
            }

            float c0 = yLo + r;
            float c1 = yHi - r;
            DrawCylinderY(c0, c1, cx, cz, r, n);
            DrawSphereLow(cx, c0, cz, r, 10, 10);
            DrawSphereLow(cx, c1, cz, r, 10, 10);
        }

        public static void DrawCapsuleAlongZ(float zLo, float zHi, float cx, float cy, float cz, float r, int n)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, cy, cz);
            Gl.glRotatef(90f, 1f, 0f, 0f);
            DrawCapsuleY(zLo, zHi, 0f, 0f, r, n);
            Gl.glPopMatrix();
        }

        public static void DrawCylinderAlongZ(float zLo, float zHi, float cx, float cy, float cz, float r, int n)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, cy, cz);
            Gl.glRotatef(90f, 1f, 0f, 0f);
            DrawCylinderY(zLo, zHi, 0f, 0f, r, n);
            Gl.glPopMatrix();
        }

        public static void DrawCylinderAlongX(float x0, float x1, float y, float z, float r, int n)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(0f, y, z);
            Gl.glRotatef(-90f, 0f, 0f, 1f);
            DrawCylinderY(x0, x1, 0f, 0f, r, n);
            Gl.glPopMatrix();
        }

        public static void DrawCylinderAlongXSideTextured(float x0, float x1, float y, float z, float r, int n, float uScale, float vRepeat)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(0f, y, z);
            Gl.glRotatef(-90f, 0f, 0f, 1f);
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                float nx = (float)Math.Cos(a);
                float nz = (float)Math.Sin(a);
                float tv = (i / (float)n) * vRepeat;
                Gl.glNormal3f(nx, 0f, nz);
                Gl.glTexCoord2f(x0 / uScale, tv);
                Gl.glVertex3f(r * nx, x0, r * nz);
                Gl.glTexCoord2f(x1 / uScale, tv);
                Gl.glVertex3f(r * nx, x1, r * nz);
            }

            Gl.glEnd();
            Gl.glPopMatrix();
        }

        public static void DrawAxisAlignedBox(float cx, float cy, float cz, float hx, float hy, float hz)
        {
            float x0 = cx - hx, x1 = cx + hx, y0 = cy - hy, y1 = cy + hy, z0 = cz - hz, z1 = cz + hz;
            BoxQuads.EmitSolidQuads(x0, y0, z0, x1, y1, z1);
        }

        public static void DrawFrustumY(float y0, float y1, float cx, float cz, float r0, float r1, int n)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, 0f, cz);
            DrawFrustumYSideUntextured(y0, y1, r0, r1, n);
            DrawFrustumYCapsLocal(y0, y1, r0, r1, n);
            Gl.glPopMatrix();
        }

        private static void DrawFrustumYSideUntextured(float y0, float y1, float r0, float r1, int n)
        {
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                float nx = (float)Math.Cos(a);
                float nz = (float)Math.Sin(a);
                float dr = r1 - r0;
                float dy = y1 - y0;
                float len = (float)Math.Sqrt(dr * dr + dy * dy);
                float ty = dr / (len + 1e-6f);
                float tr = dy / (len + 1e-6f);
                float nnx = nx * tr;
                float nny = ty;
                float nnz = nz * tr;
                Gl.glNormal3f(nnx, nny, nnz);
                Gl.glVertex3f(r0 * nx, y0, r0 * nz);
                Gl.glVertex3f(r1 * nx, y1, r1 * nz);
            }

            Gl.glEnd();
        }

        public static void DrawFrustumYSideTextured(float y0, float y1, float cx, float cz, float r0, float r1, int n, float uRepeat, float vScale)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, 0f, cz);
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                float nx = (float)Math.Cos(a);
                float nz = (float)Math.Sin(a);
                float dr = r1 - r0;
                float dy = y1 - y0;
                float len = (float)Math.Sqrt(dr * dr + dy * dy);
                float ty = dr / (len + 1e-6f);
                float tr = dy / (len + 1e-6f);
                float nnx = nx * tr;
                float nny = ty;
                float nnz = nz * tr;
                Gl.glNormal3f(nnx, nny, nnz);
                float tu = (i / (float)n) * uRepeat;
                Gl.glTexCoord2f(tu, y0 / vScale);
                Gl.glVertex3f(r0 * nx, y0, r0 * nz);
                Gl.glTexCoord2f(tu, y1 / vScale);
                Gl.glVertex3f(r1 * nx, y1, r1 * nz);
            }

            Gl.glEnd();
            Gl.glPopMatrix();
        }

        public static void DrawFrustumYCaps(float y0, float y1, float cx, float cz, float r0, float r1, int n)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, 0f, cz);
            DrawFrustumYCapsLocal(y0, y1, r0, r1, n);
            Gl.glPopMatrix();
        }

        private static void DrawFrustumYCapsLocal(float y0, float y1, float r0, float r1, int n)
        {
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0, -1, 0);
            Gl.glVertex3f(0f, y0, 0f);
            for (int i = n; i >= 0; i--)
            {
                float a = (float)(i * 2 * Math.PI / n);
                Gl.glVertex3f(r0 * (float)Math.Cos(a), y0, r0 * (float)Math.Sin(a));
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0, 1, 0);
            Gl.glVertex3f(0f, y1, 0f);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                Gl.glVertex3f(r1 * (float)Math.Cos(a), y1, r1 * (float)Math.Sin(a));
            }

            Gl.glEnd();
        }

        public static void DrawCylinderAlongXBarkRung(float x0, float x1, float y, float z, float r, int n, float uAroundRepeat, float alongScale)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(0f, y, z);
            Gl.glRotatef(-90f, 0f, 0f, 1f);
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2 * Math.PI / n);
                float nx = (float)Math.Cos(a);
                float nz = (float)Math.Sin(a);
                float tu = (i / (float)n) * uAroundRepeat;
                Gl.glNormal3f(nx, 0f, nz);
                Gl.glTexCoord2f(tu, x0 / alongScale);
                Gl.glVertex3f(r * nx, x0, r * nz);
                Gl.glTexCoord2f(tu, x1 / alongScale);
                Gl.glVertex3f(r * nx, x1, r * nz);
            }

            Gl.glEnd();
            Gl.glPopMatrix();
        }

        public static void DrawTorusXZ(float cx, float cy, float cz, float majorR, float minorR, int majorSeg, int minorSeg)
        {
            for (int i = 0; i < majorSeg; i++)
            {
                float u0 = (float)(i * 2 * Math.PI / majorSeg);
                float u1 = (float)((i + 1) * 2 * Math.PI / majorSeg);
                Gl.glBegin(Gl.GL_QUAD_STRIP);
                for (int j = 0; j <= minorSeg; j++)
                {
                    float v = (float)(j * 2 * Math.PI / minorSeg);
                    float cv = (float)Math.Cos(v);
                    float sv = (float)Math.Sin(v);
                    for (int k = 0; k < 2; k++)
                    {
                        float u = k == 0 ? u0 : u1;
                        float cu = (float)Math.Cos(u);
                        float su = (float)Math.Sin(u);
                        float nx = cv * cu;
                        float ny = sv;
                        float nz = cv * su;
                        Gl.glNormal3f(nx, ny, nz);
                        float r = majorR + minorR * cv;
                        Gl.glVertex3f(cx + r * cu, cy + minorR * sv, cz + r * su);
                    }
                }

                Gl.glEnd();
            }
        }
    }
}