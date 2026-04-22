using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class SwingSetObject
    {
        private const float PostHalfSpan = 2.05f;
        private const float BeamHalfZ = 0.16f;
        private const float PostRadiusXZ = 0.15f;
        private const float BeamY0 = 3.9f;
        private const float BeamY1 = 4.12f;
        private const float PivotY = 4.02f;
        private const float RopeArm = 3.38f;
        public static void GetFrameCollisionHalfExtents(out float halfW, out float halfD)
        {
            float m = Layout3D.MeshScale;
            float beamHalfX = PostHalfSpan + 0.12f;
            float postOuter = PostHalfSpan + PostRadiusXZ;
            halfW = Math.Max(beamHalfX, postOuter) * m;
            halfD = (BeamHalfZ + PostRadiusXZ) * m;
        }

        public static void Draw(float swingAngleRad, float swingPivotX, float swingPivotZ)
        {
            float bx = swingPivotX;
            float bz = swingPivotZ;
            float m = Layout3D.MeshScale;
            Gl.glPushMatrix();
            Gl.glTranslatef(bx, 0f, bz);
            Gl.glScalef(m, m, m);
            Gl.glTranslatef(-bx, 0f, -bz);
            Palette.GlColorDeepBrown();
            Meshes.DrawCylinderY(0f, PivotY, bx - PostHalfSpan, bz, PostRadiusXZ, 14);
            Meshes.DrawCylinderY(0f, PivotY, bx + PostHalfSpan, bz, PostRadiusXZ, 14);
            Palette.GlColorDarkOchre();
            float z0 = bz - BeamHalfZ, z1 = bz + BeamHalfZ;
            float bx0 = bx - PostHalfSpan - 0.12f, bx1 = bx + PostHalfSpan + 0.12f;
            if (Textures.Metal >= 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Metal);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
                Gl.glBegin(Gl.GL_QUADS);
                BoxQuads.EmitSolidQuadsTextured(bx0, BeamY0, z0, bx1, BeamY1, z1, tile: 0.42f, uvWorldScale: m);
                Gl.glEnd();
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }
            else
            {
                Gl.glBegin(Gl.GL_QUADS);
                BoxQuads.EmitSolidQuads(bx0, BeamY0, z0, bx1, BeamY1, z1);
                Gl.glEnd();
            }
            Palette.GlColorLightOchre();
            float capY0 = BeamY1 - 0.02f, capY1 = BeamY1 + 0.06f;
            Meshes.DrawCylinderY(capY0, capY1, bx - PostHalfSpan, bz, 0.16f, 12);
            Meshes.DrawCylinderY(capY0, capY1, bx + PostHalfSpan, bz, 0.16f, 12);
            Gl.glPushMatrix();
            Gl.glTranslatef(bx, PivotY, bz);
            Gl.glRotatef(swingAngleRad * (180f / (float)Math.PI), 1f, 0f, 0f);
            Gl.glTranslatef(0f, -RopeArm, 0f);
            DrawChainColumn(-0.48f, RopeArm, 0f, 0.038f, 14);
            DrawChainColumn(0.48f, RopeArm, 0f, 0.038f, 14);
            Palette.GlColorBaseOchre();
            Gl.glBegin(Gl.GL_QUADS);
            float w = 0.48f, y0 = -0.07f, y1 = 0.11f, dp = 0.12f;
            Gl.glNormal3f(0, 0, 1);
            Gl.glVertex3f(-w, y0, dp);
            Gl.glVertex3f(w, y0, dp);
            Gl.glVertex3f(w, y1, dp);
            Gl.glVertex3f(-w, y1, dp);
            Gl.glNormal3f(0, 0, -1);
            Gl.glVertex3f(-w, y0, -dp * 0.35f);
            Gl.glVertex3f(-w, y1, -dp * 0.35f);
            Gl.glVertex3f(w, y1, -dp * 0.35f);
            Gl.glVertex3f(w, y0, -dp * 0.35f);
            Gl.glNormal3f(-1, 0, 0);
            Gl.glVertex3f(-w, y0, -dp * 0.35f);
            Gl.glVertex3f(-w, y0, dp);
            Gl.glVertex3f(-w, y1, dp);
            Gl.glVertex3f(-w, y1, -dp * 0.35f);
            Gl.glNormal3f(1, 0, 0);
            Gl.glVertex3f(w, y0, -dp * 0.35f);
            Gl.glVertex3f(w, y1, -dp * 0.35f);
            Gl.glVertex3f(w, y1, dp);
            Gl.glVertex3f(w, y0, dp);
            Gl.glNormal3f(0, -1, 0);
            Gl.glVertex3f(-w, y0, -dp * 0.35f);
            Gl.glVertex3f(w, y0, -dp * 0.35f);
            Gl.glVertex3f(w, y0, dp);
            Gl.glVertex3f(-w, y0, dp);
            Gl.glNormal3f(0, 1, 0);
            Gl.glVertex3f(-w, y1, -dp * 0.35f);
            Gl.glVertex3f(-w, y1, dp);
            Gl.glVertex3f(w, y1, dp);
            Gl.glVertex3f(w, y1, -dp * 0.35f);
            Gl.glEnd();
            Palette.GlColorLightOchre();
            Meshes.DrawCylinderY(y1, y1 + 0.1f, -w * 0.88f, dp * 0.15f, 0.055f, 8);
            Meshes.DrawCylinderY(y1, y1 + 0.1f, w * 0.88f, dp * 0.15f, 0.055f, 8);
            Gl.glPopMatrix();
            Gl.glPopMatrix();
        }

        private static void DrawChainColumn(float x, float yTop, float z, float r, int links)
        {
            Palette.GlColorDeepBrown();
            float seg = yTop / links;
            for (int i = 0; i < links; i++)
            {
                float y0 = i * seg;
                float y1 = (i + 1) * seg;
                Meshes.DrawCylinderY(y0, y1, x, z, r, 6);
            }
        }

        public static void GetSeatWorld(float pivotX, float pivotZ, float swingAngleRad, out float sx, out float sy, out float sz)
        {
            float m = Layout3D.MeshScale;
            sy = m * PivotY - m * RopeArm * (float)Math.Cos(swingAngleRad);
            sx = pivotX;
            sz = pivotZ - m * RopeArm * (float)Math.Sin(swingAngleRad);
        }
    }
}