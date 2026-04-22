using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class VectorBackdrop
    {
        public void Draw(float scaleX, float scaleY, float offsetX, float offsetY, float swingPhase)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(offsetX, offsetY, 0f);
            Gl.glScalef(scaleX, scaleY, 1f);
            float w = Layout2D.SceneWidth;
            float h = Layout2D.SceneHeight;
            float gy = Layout2D.GroundLineY;
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glColor3f(Palette.DeepBrownR * 0.55f + Palette.SandBgR * 0.45f, Palette.DeepBrownG * 0.5f + Palette.SandBgG * 0.5f, Palette.DeepBrownB * 0.45f + Palette.SandBgB * 0.55f);
            Gl.glVertex2f(0f, 0f);
            Gl.glVertex2f(w, 0f);
            Gl.glColor3f(Palette.SandBgR * 0.92f + Palette.LightOchreR * 0.08f, Palette.SandBgG * 0.92f + Palette.LightOchreG * 0.08f, Palette.SandBgB * 0.92f + Palette.LightOchreB * 0.08f);
            Gl.glVertex2f(w, gy);
            Gl.glVertex2f(0f, gy);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            Palette.GlColorBaseOchre();
            Gl.glVertex2f(0f, gy);
            Gl.glVertex2f(w, gy);
            Palette.GlColorDarkOchre();
            Gl.glVertex2f(w, h);
            Gl.glVertex2f(0f, h);
            Gl.glEnd();
            DrawSun();
            DrawHouse();
            DrawTree();
            DrawSandboxFrame();
            DrawCloud(swingPhase);
            Gl.glPopMatrix();
        }

        private static void DrawSun()
        {
            float cx = Layout2D.SunCx;
            float cy = Layout2D.SunCy;
            float r = Layout2D.SunR;
            int n = 28;
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glColor3f(Palette.LightOchreR * 0.55f + Palette.SandBgR * 0.45f, Palette.LightOchreG * 0.55f + Palette.SandBgG * 0.45f, Palette.LightOchreB * 0.55f + Palette.SandBgB * 0.45f);
            Gl.glVertex2f(cx, cy);
            Gl.glColor3f(Palette.LightOchreR, Palette.LightOchreG, Palette.LightOchreB);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / n);
                Gl.glVertex2f(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }

            Gl.glEnd();
        }

        private static void DrawHouse()
        {
            float x = Layout2D.HouseLeft;
            float y = Layout2D.HouseTop;
            float bw = Layout2D.HouseW;
            float bh = Layout2D.HouseH;
            Gl.glBegin(Gl.GL_QUADS);
            Palette.GlColorLightOchre();
            Gl.glVertex2f(x, y + bh * 0.35f);
            Gl.glVertex2f(x + bw, y + bh * 0.35f);
            Gl.glVertex2f(x + bw, y + bh);
            Gl.glVertex2f(x, y + bh);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLES);
            Palette.GlColorCrowAccent();
            Gl.glVertex2f(x - bw * 0.06f, y + bh * 0.35f);
            Gl.glVertex2f(x + bw * 0.5f, y);
            Gl.glVertex2f(x + bw * 1.06f, y + bh * 0.35f);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            Palette.GlColorBucketVioletDeep();
            Gl.glVertex2f(x + bw * 0.38f, y + bh * 0.55f);
            Gl.glVertex2f(x + bw * 0.62f, y + bh * 0.55f);
            Gl.glVertex2f(x + bw * 0.62f, y + bh * 0.88f);
            Gl.glVertex2f(x + bw * 0.38f, y + bh * 0.88f);
            Gl.glEnd();
        }

        private static void DrawTree()
        {
            float lx = Layout2D.TreeTrunkLeft;
            float ty = Layout2D.TreeTrunkTop;
            float tw = Layout2D.TreeTrunkW;
            float th = Layout2D.TreeTrunkH;
            Gl.glBegin(Gl.GL_QUADS);
            Palette.GlColorDeepBrown();
            Gl.glVertex2f(lx, ty + th);
            Gl.glVertex2f(lx + tw, ty + th);
            Gl.glVertex2f(lx + tw * 0.85f, ty);
            Gl.glVertex2f(lx + tw * 0.15f, ty);
            Gl.glEnd();
            float ccx = Layout2D.TreeCrownCx;
            float ccy = Layout2D.TreeCrownCy;
            float[] rr = { 14f, 11f, 12f, 10f };
            float[] ox = { 0f, -10f, 8f, -4f };
            float[] oy = { 0f, 6f, -4f, 8f };
            for (int k = 0; k < 4; k++)
            {
                float cx = ccx + ox[k];
                float cy = ccy + oy[k];
                float r = rr[k];
                int n = 20;
                Gl.glBegin(Gl.GL_TRIANGLE_FAN);
                Palette.GlColorDarkOchre();
                Gl.glVertex2f(cx, cy);
                Palette.GlColorBaseOchre();
                for (int i = 0; i <= n; i++)
                {
                    float a = (float)(i * 2.0 * Math.PI / n);
                    Gl.glVertex2f(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
                }

                Gl.glEnd();
            }
        }

        private static void DrawSandboxFrame()
        {
            float x = Layout2D.SandboxOuterLeft;
            float y = Layout2D.SandboxOuterTop;
            float bw = Layout2D.SandboxOuterW;
            float bh = Layout2D.SandboxOuterH;
            float t = 2.8f;
            Palette.GlColorDeepBrown();
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glVertex2f(x - t, y - t);
            Gl.glVertex2f(x + bw + t, y - t);
            Gl.glVertex2f(x + bw + t, y);
            Gl.glVertex2f(x - t, y);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glVertex2f(x - t, y + bh);
            Gl.glVertex2f(x + bw + t, y + bh);
            Gl.glVertex2f(x + bw + t, y + bh + t);
            Gl.glVertex2f(x - t, y + bh + t);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glVertex2f(x - t, y);
            Gl.glVertex2f(x, y);
            Gl.glVertex2f(x, y + bh);
            Gl.glVertex2f(x - t, y + bh);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glVertex2f(x + bw, y);
            Gl.glVertex2f(x + bw + t, y);
            Gl.glVertex2f(x + bw + t, y + bh);
            Gl.glVertex2f(x + bw, y + bh);
            Gl.glEnd();
        }

        private static void DrawCloud(float swingPhase)
        {
            float bx = 118f + (float)Math.Sin(swingPhase * 0.7f) * 4f;
            float by = 14f;
            DrawPuff(bx, by, 9f);
            DrawPuff(bx + 10f, by + 2f, 7f);
            DrawPuff(bx + 20f, by, 8f);
        }

        private static void DrawPuff(float cx, float cy, float r)
        {
            int n = 16;
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glColor3f(Palette.SandBgR * 0.85f + Palette.LightOchreR * 0.15f, Palette.SandBgG * 0.85f + Palette.LightOchreG * 0.15f, Palette.SandBgB * 0.85f + Palette.LightOchreB * 0.15f);
            Gl.glVertex2f(cx, cy);
            Gl.glColor3f(Palette.SandBgR * 0.65f + Palette.SandBgR * 0.35f, Palette.SandBgG * 0.65f + Palette.SandBgG * 0.35f, Palette.SandBgB * 0.65f + Palette.SandBgB * 0.35f);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / n);
                Gl.glVertex2f(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }

            Gl.glEnd();
        }
    }
}
