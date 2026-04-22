using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class BoyDraw
    {
        private const float HeadCx = 0f;
        private const float HeadCy = 5.8f;
        private const float HeadR = 4.15f;

        public void Draw(float x, float y, float scaleX, float scaleY, float offsetX, float offsetY, float walkPhase)
        {
            float leg = (float)Math.Sin(walkPhase) * 2.8f;
            Gl.glPushMatrix();
            Gl.glTranslatef(offsetX, offsetY, 0f);
            Gl.glScalef(scaleX, scaleY, 1f);
            Gl.glTranslatef(x, y, 0f);
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Palette.GlColorLightOchre();
            Gl.glVertex2f(HeadCx, HeadCy);
            for (int i = 0; i <= 36; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / 36);
                Gl.glVertex2f(HeadCx + (float)Math.Cos(a) * HeadR, HeadCy + (float)Math.Sin(a) * HeadR);
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            Palette.GlColorShirtBlue();
            Gl.glVertex2f(-2.6f, HeadCy + HeadR - 0.4f);
            Gl.glVertex2f(2.6f, HeadCy + HeadR - 0.4f);
            Gl.glVertex2f(2.4f, 14.8f);
            Gl.glVertex2f(-2.4f, 14.8f);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            Palette.GlColorLightOchre();
            Gl.glVertex2f(-5.5f, 11.2f);
            Gl.glVertex2f(-2.6f, 11.8f);
            Gl.glVertex2f(-2.6f, 13.6f);
            Gl.glVertex2f(-6f, 12.8f);
            Gl.glVertex2f(2.6f, 11.8f);
            Gl.glVertex2f(5.5f, 11.2f);
            Gl.glVertex2f(6f, 12.8f);
            Gl.glVertex2f(2.6f, 13.6f);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            Palette.GlColorDeepBrown();
            Gl.glVertex2f(-2.2f, 14.8f + leg * 0.02f);
            Gl.glVertex2f(-0.8f, 14.8f - leg * 0.04f);
            Gl.glVertex2f(-0.8f, 20.5f);
            Gl.glVertex2f(-2.2f, 20.5f);
            Gl.glVertex2f(0.8f, 14.8f - leg * 0.02f);
            Gl.glVertex2f(2.2f, 14.8f + leg * 0.04f);
            Gl.glVertex2f(2.2f, 20.5f);
            Gl.glVertex2f(0.8f, 20.5f);
            Gl.glEnd();
            Gl.glPopMatrix();
        }
    }
}
