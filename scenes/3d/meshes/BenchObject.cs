using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class BenchObject
    {
        private const float SeatHalfLen = 0.92f;
        private const float SeatHalfDepth = 0.24f;
        private const float FootHalfLen = 0.78f;
        private const float CollideHalfLen = 0.98f;
        private const float CollideHalfDepth = 0.36f;

        public static void Draw()
        {
            DrawBench(Layout3D.Bench1X, Layout3D.Bench1Z, Layout3D.Bench1YawDeg);
            DrawBench(Layout3D.Bench2X, Layout3D.Bench2Z, Layout3D.Bench2YawDeg);
            DrawBench(Layout3D.Bench3X, Layout3D.Bench3Z, Layout3D.Bench3YawDeg);
        }

        public static bool PushBenchCollisions(ref float px, ref float pz, float pr)
        {
            bool hit = false;
            hit |= PushOne(Layout3D.Bench1X, Layout3D.Bench1Z, Layout3D.Bench1YawDeg, ref px, ref pz, pr);
            hit |= PushOne(Layout3D.Bench2X, Layout3D.Bench2Z, Layout3D.Bench2YawDeg, ref px, ref pz, pr);
            hit |= PushOne(Layout3D.Bench3X, Layout3D.Bench3Z, Layout3D.Bench3YawDeg, ref px, ref pz, pr);
            return hit;
        }

        private static bool PushOne(float bx, float bz, float yawDeg, ref float px, ref float pz, float pr)
        {
            GetRotatedFootprintAabb(bx, bz, yawDeg, CollideHalfLen, CollideHalfDepth, out float ax, out float az, out float hw, out float hd);
            return CollideXZ.TryPushAabb(ax, az, hw, hd, ref px, ref pz, pr);
        }

        public static void GetRotatedFootprintAabb(float bx, float bz, float yawDeg, float halfL, float halfD, out float ax, out float az, out float hw, out float hd)
        {
            float rad = yawDeg * (float)(Math.PI / 180.0);
            float c = (float)Math.Cos(rad);
            float s = (float)Math.Sin(rad);
            float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                float lx = (i & 1) == 0 ? halfL : -halfL;
                float lz = (i & 2) == 0 ? halfD : -halfD;
                float wx = bx + c * lx - s * lz;
                float wz = bz + s * lx + c * lz;
                if (wx < minX) minX = wx;
                if (wx > maxX) maxX = wx;
                if (wz < minZ) minZ = wz;
                if (wz > maxZ) maxZ = wz;
            }

            ax = (minX + maxX) * 0.5f;
            az = (minZ + maxZ) * 0.5f;
            hw = maxX - minX + 0.06f;
            hd = maxZ - minZ + 0.06f;
        }

        private static void DrawBench(float cx, float cz, float yawDeg)
        {
            const float yGround = 0.03f;
            const float legY0 = 0.04f;
            const float legY1 = 0.39f;
            const float legR = 0.038f;
            const float seatY0 = 0.38f;
            const float seatY1 = 0.45f;
            const float backZ0 = -0.26f;
            const float backY0 = 0.42f;
            const float backY1 = 0.82f;
            const float backZThick = 0.07f;
            float bw = SeatHalfLen * 0.96f;
            float bh = backY1 - backY0;

            Gl.glPushMatrix();
            Gl.glTranslatef(cx, yGround, cz);
            Gl.glRotatef(yawDeg, 0f, 1f, 0f);

            bool metal = Textures.Metal >= 0;
            if (metal)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Metal);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
            }

            Palette.GlColorDeepBrown();
            for (int side = -1; side <= 1; side += 2)
            {
                float xLeg = side * FootHalfLen;
                if (metal)
                    Meshes.DrawCylinderYSideTextured(legY0, legY1, xLeg, 0f, legR, 12, uRepeat: 1.4f, vScale: legY1 - legY0);
                else
                    Meshes.DrawCylinderY(legY0, legY1, xLeg, 0f, legR, 12);
            }

            if (metal)
            {
                Palette.GlColorDeepBrown();
                Gl.glBegin(Gl.GL_QUADS);
                float tu = 0.4f;
                Gl.glNormal3f(0f, 1f, 0f);
                Gl.glTexCoord2f(0f, 0f);
                Gl.glVertex3f(-FootHalfLen - 0.02f, legY1 - 0.02f, -0.04f);
                Gl.glTexCoord2f(tu, 0f);
                Gl.glVertex3f(FootHalfLen + 0.02f, legY1 - 0.02f, -0.04f);
                Gl.glTexCoord2f(tu, 0.12f);
                Gl.glVertex3f(FootHalfLen + 0.02f, legY1 - 0.02f, 0.04f);
                Gl.glTexCoord2f(0f, 0.12f);
                Gl.glVertex3f(-FootHalfLen - 0.02f, legY1 - 0.02f, 0.04f);
                Gl.glEnd();
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }

            Palette.GlColorLightOchre();
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(-SeatHalfLen, seatY0, -SeatHalfDepth, SeatHalfLen, seatY1, SeatHalfDepth);
            Gl.glEnd();

            Gl.glPushMatrix();
            Gl.glTranslatef(0f, backY0, backZ0);
            Gl.glRotatef(-11f, 1f, 0f, 0f);
            Palette.GlColorDarkOchre();
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(-bw, 0f, 0f, bw, bh, backZThick);
            Gl.glEnd();
            Gl.glPopMatrix();

            Gl.glPopMatrix();
        }
    }
}
