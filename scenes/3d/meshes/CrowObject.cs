using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class CrowObject
    {
        public static void Draw(float x, float y, float z, float headingRad, float wingFlapRad, float squashX, float squashY, float squashZ, float geomYawDeg, float geomScale)
        {
            float m = Layout3D.MeshScale;
            float gs = Math.Max(0.4f, Math.Min(2.2f, geomScale));
            float hy = headingRad * (180f / (float)Math.PI) + geomYawDeg;
            Gl.glPushMatrix();
            Gl.glTranslatef(x, y, z);
            Gl.glScalef(m * gs, m * gs, m * gs);
            Gl.glRotatef(hy, 0, 1, 0);
            Gl.glScalef(squashX, squashY, squashZ);
            Gl.glColor3f(Palette.CrowAccentR, Palette.CrowAccentG, Palette.CrowAccentB);
            Gl.glPushMatrix();
            Gl.glTranslatef(0f, 0.02f, 0.15f);
            Gl.glScalef(0.4f, 0.3f, 0.58f);
            Meshes.DrawSphereLow(0f, 0f, 0f, 0.5f, 14, 14);
            Gl.glPopMatrix();
            Gl.glColor3f(Palette.CrowAccentR * 1.05f, Palette.CrowAccentG * 1.05f, Palette.CrowAccentB * 1.02f);
            Gl.glPushMatrix();
            Gl.glTranslatef(0f, 0.22f, -0.28f);
            Gl.glScalef(0.24f, 0.26f, 0.3f);
            Meshes.DrawSphereLow(0f, 0f, 0f, 0.5f, 12, 12);
            Gl.glPopMatrix();
            Gl.glColor3f(Palette.DeepBrownR * 0.35f, Palette.DeepBrownG * 0.32f, Palette.DeepBrownB * 0.3f);
            DrawBeak();
            Gl.glColor3f(Palette.SandBgR * 0.95f, Palette.SandBgG * 0.95f, Palette.SandBgB * 0.92f);
            Meshes.DrawSphereLow(-0.08f, 0.28f, -0.42f, 0.055f, 8, 8);
            Meshes.DrawSphereLow(0.08f, 0.28f, -0.42f, 0.055f, 8, 8);
            Gl.glColor3f(Palette.DeepBrownR * 0.25f, Palette.DeepBrownG * 0.22f, Palette.DeepBrownB * 0.2f);
            Meshes.DrawSphereLow(-0.08f, 0.28f, -0.44f, 0.028f, 6, 6);
            Meshes.DrawSphereLow(0.08f, 0.28f, -0.44f, 0.028f, 6, 6);
            float flapDeg = wingFlapRad * (180f / (float)Math.PI);
            DrawWingShoulder(-1f);
            DrawWingShoulder(1f);
            DrawWing(-0.19f, 0.1f, 0.05f, 1f, flapDeg);
            DrawWing(0.19f, 0.1f, 0.05f, -1f, -flapDeg);
            Gl.glColor3f(Palette.CrowAccentR * 0.88f, Palette.CrowAccentG * 0.88f, Palette.CrowAccentB * 0.85f);
            DrawTailFeathers();
            Gl.glColor3f(Palette.DarkOchreR * 0.55f, Palette.DarkOchreG * 0.5f, Palette.DarkOchreB * 0.45f);
            DrawLeg(0.12f, -0.05f, 0.1f);
            DrawLeg(-0.12f, -0.05f, 0.1f);
            Gl.glPopMatrix();
        }

        private static void DrawBeak()
        {
            Gl.glColor3f(Palette.DarkOchreR, Palette.DarkOchreG, Palette.DarkOchreB);
            int n = 8;
            float tipZ = -0.95f, baseZ = -0.48f, r0 = 0.07f;
            Gl.glBegin(Gl.GL_TRIANGLES);
            for (int i = 0; i < n; i++)
            {
                float a0 = (float)(i * 2 * Math.PI / n);
                float a1 = (float)((i + 1) * 2 * Math.PI / n);
                float x0 = r0 * (float)Math.Cos(a0), z0 = baseZ + r0 * 0.1f * (float)Math.Sin(a0);
                float x1 = r0 * (float)Math.Cos(a1), z1 = baseZ + r0 * 0.1f * (float)Math.Sin(a1);
                float ny = 0.25f, nz = -0.85f;
                float len = (float)Math.Sqrt(ny * ny + nz * nz);
                ny /= len;
                nz /= len;
                Gl.glNormal3f(0f, ny, nz);
                Gl.glVertex3f(0f, 0.26f, tipZ);
                Gl.glNormal3f((float)Math.Cos(a0), 0.15f, (float)Math.Sin(a0) - 0.5f);
                Gl.glVertex3f(x0, 0.22f, z0);
                Gl.glNormal3f((float)Math.Cos(a1), 0.15f, (float)Math.Sin(a1) - 0.5f);
                Gl.glVertex3f(x1, 0.22f, z1);
            }

            Gl.glEnd();
        }

        private static void DrawWingShoulder(float sideSign)
        {
            Gl.glColor3f(Palette.CrowAccentR * 0.96f, Palette.CrowAccentG * 0.96f, Palette.CrowAccentB * 0.93f);
            Gl.glPushMatrix();
            Gl.glTranslatef(sideSign * 0.17f, 0.1f, 0.08f);
            Gl.glScalef(0.14f, 0.1f, 0.16f);
            Gl.glRotatef(sideSign * 22f, 0f, 1f, 0f);
            Meshes.DrawSphereLow(0f, 0f, 0f, 0.5f, 10, 10);
            Gl.glPopMatrix();
        }

        private static void DrawWing(float attachX, float attachY, float attachZ, float sideSign, float flapDeg)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(attachX, attachY, attachZ);
            Gl.glRotatef(flapDeg, 0, 0, 1);
            Gl.glRotatef(sideSign * 8f, 1, 0, 0);
            float th = 0.07f;
            float halfTh = 0.05f;
            Gl.glColor3f(Palette.CrowAccentR * 0.92f, Palette.CrowAccentG * 0.92f, Palette.CrowAccentB * 0.9f);
            float x0 = 0f, x1 = sideSign * -0.88f;
            float yb = -0.04f, yt = 0.22f;
            float zf = 0.18f, zb = -0.22f;
            float tAf = zf + th, tAb = zb - th;
            float tBf = zf * 0.6f + th, tBb = zb * 0.5f - th;
            float xt = x1 * 0.92f;
            float ytt = yt * 0.85f;
            float tipZf = th * 0.2f;
            float tipZb = -th * 0.2f;
            float p0x = x0, p0y = yt, p0z = tAb;
            float p1x = x0, p1y = yt, p1z = tAf;
            float p2x = xt, p2y = ytt, p2z = tBf;
            float p3x = x1, p3y = yb, p3z = tipZf;
            float p4x = x1, p4y = yb, p4z = tipZb;
            float p5x = xt, p5y = ytt, p5z = tBb;
            float cx = (p0x + p1x + p2x + p3x + p4x + p5x) / 6f;
            float cy = (p0y + p1y + p2y + p3y + p4y + p5y) / 6f;
            float cz = (p0z + p1z + p2z + p3z + p4z + p5z) / 6f;
            void emitSide(float ax, float ay, float az, float bx, float by, float bz)
            {
                float dx = bx - ax, dz = bz - az;
                float nx = -dz * (2f * halfTh);
                float ny = 0f;
                float nz = dx * (2f * halfTh);
                float nl = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
                if (nl > 1e-5f)
                {
                    nx /= nl;
                    ny /= nl;
                    nz /= nl;
                }

                Gl.glNormal3f(nx, ny, nz);
                Gl.glVertex3f(ax, ay - halfTh, az);
                Gl.glVertex3f(bx, by - halfTh, bz);
                Gl.glVertex3f(bx, by + halfTh, bz);
                Gl.glVertex3f(ax, ay + halfTh, az);
            }

            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0f, 1f, 0f);
            Gl.glVertex3f(cx, cy + halfTh, cz);
            Gl.glVertex3f(p0x, p0y + halfTh, p0z);
            Gl.glVertex3f(p1x, p1y + halfTh, p1z);
            Gl.glVertex3f(p2x, p2y + halfTh, p2z);
            Gl.glVertex3f(p3x, p3y + halfTh, p3z);
            Gl.glVertex3f(p4x, p4y + halfTh, p4z);
            Gl.glVertex3f(p5x, p5y + halfTh, p5z);
            Gl.glVertex3f(p0x, p0y + halfTh, p0z);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0f, -1f, 0f);
            Gl.glVertex3f(cx, cy - halfTh, cz);
            Gl.glVertex3f(p0x, p0y - halfTh, p0z);
            Gl.glVertex3f(p5x, p5y - halfTh, p5z);
            Gl.glVertex3f(p4x, p4y - halfTh, p4z);
            Gl.glVertex3f(p3x, p3y - halfTh, p3z);
            Gl.glVertex3f(p2x, p2y - halfTh, p2z);
            Gl.glVertex3f(p1x, p1y - halfTh, p1z);
            Gl.glVertex3f(p0x, p0y - halfTh, p0z);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            emitSide(p0x, p0y, p0z, p1x, p1y, p1z);
            emitSide(p1x, p1y, p1z, p2x, p2y, p2z);
            emitSide(p2x, p2y, p2z, p3x, p3y, p3z);
            emitSide(p3x, p3y, p3z, p4x, p4y, p4z);
            emitSide(p4x, p4y, p4z, p5x, p5y, p5z);
            emitSide(p5x, p5y, p5z, p0x, p0y, p0z);
            Gl.glEnd();
            Gl.glPopMatrix();
        }

        private static void DrawTailFeathers()
        {
            for (int i = -1; i <= 1; i++)
            {
                Gl.glPushMatrix();
                Gl.glTranslatef(i * 0.1f, 0f, 0.52f);
                Gl.glRotatef(i * 14f, 0, 1, 0);
                Gl.glRotatef(-35f, 1, 0, 0);
                Gl.glBegin(Gl.GL_QUADS);
                Meshes.DrawAxisAlignedBox(0f, 0f, 0f, 0.06f, 0.04f, 0.38f);
                Gl.glEnd();
                Gl.glPopMatrix();
            }
        }

        private static void DrawLeg(float ox, float oy, float oz)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(ox, oy, oz);
            Gl.glColor3f(Palette.DarkOchreR * 0.7f, Palette.DarkOchreG * 0.65f, Palette.DarkOchreB * 0.6f);
            Meshes.DrawCylinderY(-0.2f, 0f, 0f, 0f, 0.045f, 8);
            Gl.glTranslatef(0f, -0.24f, 0.04f);
            Gl.glBegin(Gl.GL_QUADS);
            Meshes.DrawAxisAlignedBox(0f, 0f, 0f, 0.05f, 0.03f, 0.1f);
            Gl.glEnd();
            Gl.glPopMatrix();
        }
    }
}