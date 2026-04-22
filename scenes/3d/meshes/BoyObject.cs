using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class BoyObject
    {
        private const int Seg = 14;
        private const float BodyY0 = 0.72f;
        private const float BodyY1 = 1.14f;
        private const float BodyR = 0.134f;
        private const float HeadR = 0.198f;
        private const float HeadCy = BodyY1 + HeadR - 0.062f;
        private const float LegX = 0.104f;
        private const float LegY0 = 0.035f;
        private const float LegY1 = BodyY0;
        private const float LegR = 0.062f;
        private const float ShoulderX = 0.252f;
        private const float ShoulderY = 1.06f;
        private const float ArmLen = 0.465f;
        private const float ArmR = 0.038f;
        private const float ArmOutwardDeg = 12f;
        private const float MaxArmSwingXDeg = 14f;
        private const float IdleArmAlongBodyDeg = 3.2f;
        private const float MaxLegSwingDeg = 19f;
        private const float ShirtR = 0.38f, ShirtG = 0.64f, ShirtB = 0.90f;
        public static void Draw(float x, float z, float yawRad, float bobPhase, float walkPhase, float yExtra, float moveSpeed, float geomYawDeg, float geomScale)
        {
            float m = Layout3D.MeshScale;
            float blend = SmoothMove01(moveSpeed);
            float stride = (float)Math.Sin(walkPhase);
            float stride2 = (float)Math.Sin(walkPhase * 2f);
            float idleBob = 0.028f * (float)Math.Sin(bobPhase * 2f);
            float walkBob = 0.018f * Math.Abs(stride2) * blend;
            float bob = idleBob * (1f - blend) + (idleBob * 0.35f + walkBob) * blend;
            float gs = Math.Max(0.4f, Math.Min(2.2f, geomScale));
            Gl.glPushMatrix();
            Gl.glTranslatef(x, 0f, z);
            Gl.glScalef(m, m, m);
            Gl.glTranslatef(-x, 0f, -z);
            Gl.glTranslatef(x, yExtra, z);
            Gl.glRotatef(yawRad * (180f / (float)Math.PI), 0, 1, 0);
            Gl.glRotatef(geomYawDeg, 0, 1, 0);
            Gl.glScalef(gs, gs, gs);
            Gl.glTranslatef(0f, bob, 0f);
            float legSwing = MaxLegSwingDeg * blend + 7f * (1f - blend);
            DrawLeg(-LegX, stride * legSwing);
            DrawLeg(LegX, -stride * legSwing);
            Gl.glColor3f(ShirtR, ShirtG, ShirtB);
            Meshes.DrawCylinderY(BodyY0, BodyY1, 0f, 0f, BodyR, Seg);
            float along = IdleArmAlongBodyDeg * (float)Math.Sin(bobPhase * 2.15f);
            float walkX = MaxArmSwingXDeg * blend * stride;
            float leftSwingX = -walkX + along * (0.55f + 0.45f * (1f - blend));
            float rightSwingX = walkX - along * (0.55f + 0.45f * (1f - blend));
            DrawArm(-ShoulderX, ShoulderY, -ArmOutwardDeg, leftSwingX);
            DrawArm(ShoulderX, ShoulderY, ArmOutwardDeg, rightSwingX);
            Gl.glColor3f(Palette.LightOchreR * 1.06f, Palette.LightOchreG * 1.04f, Palette.LightOchreB * 0.98f);
            Meshes.DrawSphereLow(0f, HeadCy, 0f, HeadR, 16, 16);
            Gl.glPopMatrix();
        }

        private static float SmoothMove01(float speed)
        {
            const float lo = 0.12f;
            const float hi = 4.8f;
            if (speed <= lo)
                return 0f;
            if (speed >= hi)
                return 1f;
            float t = (speed - lo) / (hi - lo);
            return t * t * (3f - 2f * t);
        }

        private static void DrawLeg(float lx, float swingDeg)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(lx, LegY1, 0f);
            Gl.glRotatef(swingDeg, 1f, 0f, 0f);
            Gl.glTranslatef(0f, -LegY1, 0f);
            Gl.glColor3f(Palette.DeepBrownR * 0.95f, Palette.DeepBrownG * 0.95f, Palette.DeepBrownB * 0.92f);
            Meshes.DrawCylinderY(LegY0, LegY1, 0f, 0f, LegR, Seg);
            Gl.glPopMatrix();
        }

        private static void DrawArm(float shoulderX, float shoulderY, float outwardZDeg, float swingXDeg)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(shoulderX, shoulderY, 0f);
            Gl.glRotatef(swingXDeg, 1f, 0f, 0f);
            Gl.glRotatef(outwardZDeg, 0f, 0f, 1f);
            Gl.glColor3f(Palette.BaseOchreR * 0.95f, Palette.BaseOchreG * 0.95f, Palette.BaseOchreB * 0.92f);
            Meshes.DrawCylinderY(0f, -ArmLen, 0f, 0f, ArmR, Seg);
            Gl.glPopMatrix();
        }
    }
}