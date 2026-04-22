using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class GlSun
    {
        private static readonly float[] AmbientBase =
        {
            0.52f,
            0.44f,
            0.34f,
            1.0f
        };
        private static readonly float[] DiffuseBase =
        {
            0.98f,
            0.82f,
            0.58f,
            1.0f
        };
        private static readonly float[] SpecularBase =
        {
            0.55f,
            0.48f,
            0.38f,
            1.0f
        };
        private static readonly float[] WorkAmbient = new float[4];
        private static readonly float[] WorkDiffuse = new float[4];
        private static readonly float[] WorkSpecular = new float[4];
        public static void Apply(float sunX, float sunY, float sunZ, float reconciliation, float lightLevel = 1f)
        {
            reconciliation = Clamp01(reconciliation);
            float lv = lightLevel;
            if (lv < 0.2f)
                lv = 0.2f;
            if (lv > 2f)
                lv = 2f;
            float warm = reconciliation * 0.22f;
            WorkAmbient[0] = (AmbientBase[0] + warm * 0.12f) * lv;
            WorkAmbient[1] = (AmbientBase[1] + warm * 0.10f) * lv;
            WorkAmbient[2] = (AmbientBase[2] - warm * 0.06f) * lv;
            WorkAmbient[3] = AmbientBase[3];
            WorkDiffuse[0] = (DiffuseBase[0]) * lv;
            WorkDiffuse[1] = (DiffuseBase[1] - warm * 0.08f) * lv;
            WorkDiffuse[2] = (DiffuseBase[2] - warm * 0.18f) * lv;
            WorkDiffuse[3] = DiffuseBase[3];
            WorkSpecular[0] = SpecularBase[0] * Math.Min(1.15f, lv);
            WorkSpecular[1] = SpecularBase[1] * Math.Min(1.15f, lv);
            WorkSpecular[2] = SpecularBase[2] * Math.Min(1.15f, lv);
            WorkSpecular[3] = SpecularBase[3];
            Gl.glLightfv(Gl.GL_LIGHT0, Gl.GL_AMBIENT, WorkAmbient);
            Gl.glLightfv(Gl.GL_LIGHT0, Gl.GL_DIFFUSE, WorkDiffuse);
            Gl.glLightfv(Gl.GL_LIGHT0, Gl.GL_SPECULAR, WorkSpecular);
            float[] pos =
            {
                sunX,
                sunY,
                sunZ,
                1.0f
            };
            Gl.glLightfv(Gl.GL_LIGHT0, Gl.GL_POSITION, pos);
        }

        public static void DefaultMaterial()
        {
            float[] matSpec =
            {
                0.28f,
                0.24f,
                0.18f,
                1.0f
            };
            float[] matShin =
            {
                22.0f
            };
            Gl.glMaterialfv(Gl.GL_FRONT, Gl.GL_SPECULAR, matSpec);
            Gl.glMaterialfv(Gl.GL_FRONT, Gl.GL_SHININESS, matShin);
        }

        private static float Clamp01(float v)
        {
            if (v < 0f)
                return 0f;
            if (v > 1f)
                return 1f;
            return v;
        }
    }
}