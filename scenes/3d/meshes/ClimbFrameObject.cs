using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class ClimbFrameObject
    {
        public const float GroupHalfExtentX = 2.67f * Layout3D.MeshScale;
        public const float GroupHalfExtentZ = 0.32f * Layout3D.MeshScale;
        public static void GetCollisionFootprint(out float ax, out float az, out float hw, out float hd)
        {
            float m = Layout3D.MeshScale;
            const float sideOffset = 1.96f;
            const float sideHalfW = 0.62f;
            const float maxPostR = 0.11f;
            float extentXMesh = sideOffset + sideHalfW + maxPostR;
            ax = Layout3D.ClimbX;
            az = Layout3D.ClimbZ;
            hw = 2f * extentXMesh * m;
            hd = 2f * maxPostR * m;
        }

        public static void Draw()
        {
            float oz = Layout3D.ClimbZ;
            float cx = Layout3D.ClimbX;
            const float sideOffsetX = 1.96f;
            float m = Layout3D.MeshScale;
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, 0f, oz);
            Gl.glScalef(m, m, m);
            Gl.glTranslatef(-cx, 0f, -oz);
            DrawPanel(cx, oz, m, halfW: 0.95f, h: 3.2f, postR: 0.11f, rungR: 0.05f, rungCount: 8);
            DrawPanel(cx - sideOffsetX, oz, m, halfW: 0.62f, h: 4.2f, postR: 0.09f, rungR: 0.042f, rungCount: 11);
            DrawPanel(cx + sideOffsetX, oz, m, halfW: 0.62f, h: 4.2f, postR: 0.09f, rungR: 0.042f, rungCount: 11);
            Gl.glPopMatrix();
        }

        private static void DrawPanel(float ox, float oz, float meshScale, float halfW, float h, float postR, float rungR, int rungCount)
        {
            Palette.GlColorDeepBrown();
            Meshes.DrawCylinderY(0f, h, ox - halfW, oz, postR, 14);
            Meshes.DrawCylinderY(0f, h, ox + halfW, oz, postR, 14);
            Palette.GlColorDarkOchre();
            bool barkRungs = Textures.Bark >= 0;
            bool metalRungs = !barkRungs && Textures.Metal >= 0;
            if (barkRungs)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Bark);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
            }
            else if (metalRungs)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Metal);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
            }

            float span = 2f * halfW;
            for (int i = 1; i <= rungCount; i++)
            {
                float y = (h / (rungCount + 1)) * i;
                if (barkRungs)
                    Meshes.DrawCylinderAlongXBarkRung(ox - halfW, ox + halfW, y, oz, rungR, 12, uAroundRepeat: 1.65f * meshScale, alongScale: Math.Max(0.55f, span * 0.55f) / meshScale);
                else if (metalRungs)
                    Meshes.DrawCylinderAlongXSideTextured(ox - halfW, ox + halfW, y, oz, rungR, 12, uScale: 1.1f / meshScale, vRepeat: 1f * meshScale);
                else
                    Meshes.DrawCylinderAlongX(ox - halfW, ox + halfW, y, oz, rungR, 12);
            }

            if (barkRungs || metalRungs)
                Gl.glDisable(Gl.GL_TEXTURE_2D);

            Palette.GlColorBaseOchre();
            float capY = h + 0.05f;
            Meshes.DrawCylinderAlongX(ox - halfW, ox + halfW, capY, oz, rungR * 0.95f, 12);
            Meshes.DrawCylinderY(h, capY + 0.08f, ox - halfW, oz, postR * 1.05f, 12);
            Meshes.DrawCylinderY(h, capY + 0.08f, ox + halfW, oz, postR * 1.05f, 12);
        }
    }
}