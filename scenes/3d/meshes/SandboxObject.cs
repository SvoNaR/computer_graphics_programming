using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class SandboxObject
    {
        public const float SandRadius = 3.38f * Layout3D.MeshScale;
        public const float OuterRadius = 3.92f * Layout3D.MeshScale;
        public static float CenterX => Layout3D.SandboxX;
        public static float CenterZ => Layout3D.SandboxZ;

        public static void GetUmbrellaShadowGeometry(float phase, out float sandSurfaceY, out float poleMidY, out float canopyCenterY, out float canopyRadius)
        {
            float m = Layout3D.MeshScale;
            float sandR = SandRadius;
            sandSurfaceY = 0.1f * m;
            float poleH = (1.72f + 0.018f * (float)Math.Sin(phase)) * m;
            float canopyR = sandR * 0.54f;
            if (canopyR > sandR - 0.35f * m)
                canopyR = sandR - 0.35f * m;
            if (canopyR < 0.45f * m)
                canopyR = 0.45f * m;
            float coneH = 0.26f + canopyR * 0.07f;
            poleMidY = sandSurfaceY + poleH * 0.5f;
            canopyCenterY = poleH + coneH * 0.48f;
            canopyRadius = canopyR;
        }

        public static void Draw(float phase)
        {
            float cx = CenterX;
            float cz = CenterZ;
            float sandR = SandRadius;
            float outerR = OuterRadius;
            float m = Layout3D.MeshScale;
            float wallY0 = 0.06f * m;
            float wallY1 = 0.36f * m;
            float sandY = 0.1f * m;
            DrawSandFill(cx, cz, sandR, sandY);
            Palette.GlColorDarkOchre();
            DrawRingWall(cx, cz, outerR, sandR + 0.04f * m, wallY0, wallY1, 32);
            DrawUmbrella(cx, cz, phase, sandR, sandY);
        }

        private static void DrawSandFill(float cx, float cz, float sandR, float sandY)
        {
            if (Textures.Sand < 0)
            {
                Palette.GlColorLightOchre();
                Gl.glBegin(Gl.GL_TRIANGLE_FAN);
                Gl.glNormal3f(0f, 1f, 0f);
                Gl.glVertex3f(cx, sandY, cz);
                int n = 28;
                for (int i = 0; i <= n; i++)
                {
                    float a = (float)(i * 2 * Math.PI / n);
                    Gl.glVertex3f(cx + sandR * (float)Math.Cos(a), sandY, cz + sandR * (float)Math.Sin(a));
                }

                Gl.glEnd();
                return;
            }

            const float tile = 1.85f;
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Sand);
            Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
            Palette.GlColorLightOchre();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0f, 1f, 0f);
            Gl.glTexCoord2f(cx / tile, cz / tile);
            Gl.glVertex3f(cx, sandY, cz);
            int seg = 28;
            for (int i = 0; i <= seg; i++)
            {
                float a = (float)(i * 2 * Math.PI / seg);
                float x = cx + sandR * (float)Math.Cos(a);
                float z = cz + sandR * (float)Math.Sin(a);
                Gl.glTexCoord2f(x / tile, z / tile);
                Gl.glVertex3f(x, sandY, z);
            }

            Gl.glEnd();
            Gl.glDisable(Gl.GL_TEXTURE_2D);
        }

        private static void DrawRingWall(float cx, float cz, float rOuter, float rInner, float y0, float y1, int n)
        {
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / n);
                float ca = (float)Math.Cos(a);
                float sa = (float)Math.Sin(a);
                Gl.glNormal3f(-ca, 0f, -sa);
                Gl.glVertex3f(cx + rInner * ca, y0, cz + rInner * sa);
                Gl.glVertex3f(cx + rInner * ca, y1, cz + rInner * sa);
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / n);
                float ca = (float)Math.Cos(a);
                float sa = (float)Math.Sin(a);
                float nx = ca;
                float nz = sa;
                Gl.glNormal3f(nx, 0f, nz);
                Gl.glVertex3f(cx + rOuter * ca, y0, cz + rOuter * sa);
                Gl.glVertex3f(cx + rOuter * ca, y1, cz + rOuter * sa);
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUAD_STRIP);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / n);
                float ca = (float)Math.Cos(a);
                float sa = (float)Math.Sin(a);
                Gl.glNormal3f(0f, 1f, 0f);
                Gl.glVertex3f(cx + rInner * ca, y1, cz + rInner * sa);
                Gl.glVertex3f(cx + rOuter * ca, y1, cz + rOuter * sa);
            }

            Gl.glEnd();
        }

        private static void DrawUmbrella(float cx, float cz, float phase, float sandR, float sandY)
        {
            float m = Layout3D.MeshScale;
            float poleH = (1.72f + 0.018f * (float)Math.Sin(phase)) * m;
            float canopyR = sandR * 0.54f;
            if (canopyR > sandR - 0.35f * m)
                canopyR = sandR - 0.35f * m;
            if (canopyR < 0.45f * m)
                canopyR = 0.45f * m;
            float coneH = (0.26f + canopyR * 0.07f);
            float poleR = 0.048f * m;
            float tipR0 = 0.048f * m + canopyR * 0.014f;
            float tipR1 = 0.012f * m + canopyR * 0.003f;
            Palette.GlColorDeepBrown();
            Meshes.DrawCylinderY(sandY, poleH, cx, cz, poleR, 12);
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, poleH, cz);
            Palette.GlColorBaseOchre();
            int n = 12;
            Gl.glBegin(Gl.GL_TRIANGLES);
            for (int i = 0; i < n; i++)
            {
                float a0 = (float)(i * 2 * Math.PI / n);
                float a1 = (float)((i + 1) * 2 * Math.PI / n);
                float x0 = canopyR * (float)Math.Cos(a0), z0 = canopyR * (float)Math.Sin(a0);
                float x1 = canopyR * (float)Math.Cos(a1), z1 = canopyR * (float)Math.Sin(a1);
                float ny = canopyR / (float)Math.Sqrt(canopyR * canopyR + coneH * coneH);
                float nr = coneH / (float)Math.Sqrt(canopyR * canopyR + coneH * coneH);
                Gl.glNormal3f(x0 / canopyR * nr, ny, z0 / canopyR * nr);
                Gl.glVertex3f(0f, coneH, 0f);
                Gl.glNormal3f(x0 / canopyR * nr, ny, z0 / canopyR * nr);
                Gl.glVertex3f(x0, 0.02f, z0);
                Gl.glNormal3f(x1 / canopyR * nr, ny, z1 / canopyR * nr);
                Gl.glVertex3f(x1, 0.02f, z1);
            }

            Gl.glEnd();
            Palette.GlColorCrowAccent();
            Meshes.DrawFrustumY(coneH - 0.02f, coneH + 0.14f, 0f, 0f, tipR0, tipR1, 10);
            Gl.glPopMatrix();
        }
    }
}