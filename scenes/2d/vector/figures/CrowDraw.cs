using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class CrowDraw
    {
        public void Draw(float x, float y, float scaleX, float scaleY, float offsetX, float offsetY, float wingPhase)
        {
            float flap = (float)Math.Sin(wingPhase) * 0.35f;
            Gl.glPushMatrix();
            Gl.glTranslatef(offsetX, offsetY, 0f);
            Gl.glScalef(scaleX, scaleY, 1f);
            Gl.glTranslatef(x, y, 0f);
            Gl.glRotatef(-8f, 0f, 0f, 1f);
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Palette.GlColorCrowAccent();
            Gl.glVertex2f(0f, 0f);
            Gl.glColor3f(Palette.CrowAccentR * 0.88f + Palette.DeepBrownR * 0.12f, Palette.CrowAccentG * 0.88f + Palette.DeepBrownG * 0.12f, Palette.CrowAccentB * 0.88f + Palette.DeepBrownB * 0.12f);
            for (int i = 0; i <= 14; i++)
            {
                float a = (float)(Math.PI * 0.15 + i * Math.PI * 0.52 / 14);
                Gl.glVertex2f((float)Math.Cos(a) * 5f, (float)Math.Sin(a) * 3.2f - 1f);
            }

            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLES);
            Palette.GlColorCrowAccent();
            Gl.glVertex2f(4f, -1f);
            Gl.glVertex2f(10f, -2f + flap * 4f);
            Gl.glVertex2f(4f, 1f);
            Gl.glVertex2f(-4f, -1f);
            Gl.glVertex2f(-10f, -2f + flap * 4f);
            Gl.glVertex2f(-4f, 1f);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLES);
            Palette.GlColorDeepBrown();
            Gl.glVertex2f(5f, 0f);
            Gl.glVertex2f(11f, 0.5f);
            Gl.glVertex2f(5.5f, 2f);
            Gl.glEnd();
            Gl.glPopMatrix();
        }
    }
}
