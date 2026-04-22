using System;
using System.Drawing;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class DragonFractal
    {
        private readonly DragonCurve _curve = new DragonCurve();

        public void Draw(float scaleX, float scaleY, float offsetX, float offsetY)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(offsetX, offsetY, 0f);
            Gl.glScalef(scaleX, scaleY, 1f);
            DrawEmbedded(true);
            Gl.glPopMatrix();
        }

        public void DrawEmbedded(bool fillSandboxBackground)
        {
            Layout2D.SandboxInnerRect(out float il, out float it, out float iw, out float ih);
            if (fillSandboxBackground)
            {
                Gl.glDisable(Gl.GL_TEXTURE_2D);
                Gl.glBegin(Gl.GL_QUADS);
                Palette.GlColorSandBg();
                Gl.glVertex2f(il, it);
                Gl.glVertex2f(il + iw, it);
                Palette.GlColorLightOchre();
                Gl.glVertex2f(il + iw, it + ih);
                Gl.glVertex2f(il, it + ih);
                Gl.glEnd();
            }

            var poly = _curve.BuildPolyline(11, 1f);
            if (poly.Count < 2)
                return;

            float minX = poly[0].X, maxX = poly[0].X, minY = poly[0].Y, maxY = poly[0].Y;
            for (int i = 1; i < poly.Count; i++)
            {
                var p = poly[i];
                if (p.X < minX)
                    minX = p.X;
                if (p.X > maxX)
                    maxX = p.X;
                if (p.Y < minY)
                    minY = p.Y;
                if (p.Y > maxY)
                    maxY = p.Y;
            }

            float cw = maxX - minX;
            float ch = maxY - minY;
            float pad = 0.08f * Math.Min(iw, ih);
            float sx = cw > 1e-4f ? (iw - 2f * pad) / cw : 1f;
            float sy = ch > 1e-4f ? (ih - 2f * pad) / ch : 1f;
            float s = sx < sy ? sx : sy;
            float cx = (minX + maxX) * 0.5f;
            float cy = (minY + maxY) * 0.5f;
            float ox = il + iw * 0.5f;
            float oy = it + ih * 0.5f;
            Gl.glPushMatrix();
            Gl.glTranslatef(ox, oy, 0f);
            Gl.glRotatef(18f, 0f, 0f, 1f);
            Gl.glScalef(s, s, 1f);
            Gl.glTranslatef(-cx, -cy, 0f);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glLineWidth(1.65f);
            Gl.glBegin(Gl.GL_LINE_STRIP);
            Palette.GlColorDarkOchre();
            foreach (PointF p in poly)
                Gl.glVertex2f(p.X, p.Y);

            Gl.glEnd();
            Gl.glLineWidth(1f);
            Gl.glPopMatrix();
        }
    }
}
