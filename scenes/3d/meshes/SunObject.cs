using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class SunObject
    {
        public static void DrawGlow(float cx, float cy, float cz, float coreRadius, float haloRadius)
        {
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glColor4f(0.98f, 0.78f, 0.48f, 0.38f);
            Meshes.DrawSphereLow(cx, cy, cz, haloRadius, 10, 12);
            Gl.glColor4f(1f, 0.88f, 0.62f, 1f);
            Meshes.DrawSphereLow(cx, cy, cz, coreRadius, 12, 14);
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glEnable(Gl.GL_LIGHTING);
        }

        public static void DrawHorizonMarker(float sunX, float sunY, float sunZ)
        {
            float len = (float)Math.Sqrt(sunX * sunX + sunY * sunY + sunZ * sunZ);
            if (len < 0.01f)
                return;
            float k = 108f / len;
            float px = sunX * k;
            float py = sunY * k + 6f;
            float pz = sunZ * k;
            DrawGlow(px, py, pz, coreRadius: 4.2f, haloRadius: 7.5f);
        }
    }
}