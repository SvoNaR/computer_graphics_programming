using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class TreeObject
    {
        private const int CrownSegs = 24;
        public static void Draw()
        {
            float m = Layout3D.MeshScale;
            float bx = Layout3D.FormerTreeX;
            float bz = Layout3D.FormerTreeZ;
            Gl.glPushMatrix();
            Gl.glTranslatef(bx, 0f, bz);
            Gl.glScalef(m, m, m);
            DrawTrunk(m);
            DrawSideBranch(m);
            DrawCrown(m);
            Gl.glPopMatrix();
        }

        private static void DrawTrunk(float meshScale)
        {
            float top = Layout3D.TreeTrunkTopMeshY;
            float r0 = Layout3D.TreeTrunkBaseRadiusMesh;
            float r1 = Layout3D.TreeTrunkTopRadiusMesh;
            Palette.GlColorDeepBrown();
            if (Textures.Bark >= 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Bark);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
                Meshes.DrawFrustumYSideTextured(0f, top, 0f, 0f, r0, r1, 14, uRepeat: 2.4f * meshScale, vScale: Math.Max(0.35f, top * 0.42f) / meshScale);
                Gl.glDisable(Gl.GL_TEXTURE_2D);
                Meshes.DrawFrustumYCaps(0f, top, 0f, 0f, r0, r1, 14);
            }
            else
                Meshes.DrawFrustumY(0f, top, 0f, 0f, r0, r1, 14);
        }

        private static void DrawSideBranch(float meshScale)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(0f, Layout3D.TreeBranchAttachY, 0f);
            Gl.glRotatef(Layout3D.NestBranchYawDeg, 0f, 1f, 0f);
            Gl.glRotatef(Layout3D.NestBranchPitchDeg, 1f, 0f, 0f);
            float len = Layout3D.NestBranchLengthMesh;
            Palette.GlColorDarkOchre();
            if (Textures.Bark >= 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Bark);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
                Meshes.DrawCylinderYSideTextured(0f, len, 0f, 0f, 0.07f, 10, uRepeat: 2f * meshScale, vScale: Math.Max(0.12f, len * 0.85f) / meshScale);
                Gl.glDisable(Gl.GL_TEXTURE_2D);
                Meshes.DrawCylinderYCaps(0f, len, 0f, 0f, 0.07f, 10);
            }
            else
                Meshes.DrawCylinderY(0f, len, 0f, 0f, 0.07f, 10);

            Gl.glPopMatrix();
        }

        private static void DrawCrown(float meshScale)
        {
            float y0 = Layout3D.TreeTrunkTopMeshY;
            float cy = y0 + 0.4f;
            float cr = 1.34f;
            if (Textures.Foliage >= 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Foliage);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
                Palette.GlColorBaseOchre();
                Meshes.DrawSphereLowTextured(0f, cy, 0f, cr, CrownSegs, CrownSegs, 2.1f * meshScale, 1.15f * meshScale);
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }
            else
            {
                Palette.GlColorBaseOchre();
                Meshes.DrawSphereLow(0f, cy, 0f, cr, CrownSegs, CrownSegs);
            }
        }
    }
}