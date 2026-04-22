using System;

namespace project_PRI122_Smirnov
{
    public static class Layout3D
    {
        public const float GroundHalf = 20.5f;
        public const float MeshScale = 1.22f;
        public const float HouseX = 0f;
        public const float HouseZ = 0f;
        public const float HouseBodyHalf = 1.22f;
        public static float SlideFootZ => HouseZ + MeshScale * HouseBodyHalf * 0.14f;

        public const float SwingX = -9.6f;
        public const float SwingZ = 2.2f;
        public const float SandboxX = 10.1f;
        public const float SandboxZ = -4.7f;
        public const float ClimbX = 11f;
        public const float ClimbZ = 6.2f;
        public const float FormerTreeX = -4.2f;
        public const float FormerTreeZ = -12.6f;
        public static readonly float NestWorldX;
        public static readonly float NestWorldY;
        public static readonly float NestWorldZ;
        static Layout3D()
        {
            NestBranchMeshPoint(NestAlongBranchMesh, out float nx, out float ny, out float nz);
            ny += NestMeshLiftY;
            NestWorldX = FormerTreeX + MeshScale * nx;
            NestWorldY = MeshScale * ny;
            NestWorldZ = FormerTreeZ + MeshScale * nz;
        }

        private static float BucketHorizLen => (float)Math.Sqrt(3.85 * 3.85 + 2.45 * 2.45);
        public static float BucketBaseX => SandboxX + 3.85f / BucketHorizLen * (SandboxObject.OuterRadius + 0.68f);
        public static float BucketBaseZ => SandboxZ + 2.45f / BucketHorizLen * (SandboxObject.OuterRadius + 0.68f);

        public const float BallX = SandboxX - 2.05f;
        public const float BallZ = SandboxZ + 2.1f;
        public const float SlideFootX = -4.85f;

        public const float Bench1X = -6.85f;
        public const float Bench1Z = 3.55f;
        public const float Bench1YawDeg = 78f;

        public const float Bench2X = 7.35f;
        public const float Bench2Z = -0.85f;
        public const float Bench2YawDeg = -38f;

        public const float Bench3X = 1.4f;
        public const float Bench3Z = 8.15f;
        public const float Bench3YawDeg = 198f;
        public const float TreeTrunkTopMeshY = 5.35f;
        public const float TreeBranchAttachY = TreeTrunkTopMeshY * 0.5f;
        public const float NestBranchYawDeg = 50f;
        public const float NestBranchPitchDeg = -76f;
        public const float NestBranchLengthMesh = 1.72f;
        public const float NestAlongBranchMesh = 1.18f;
        public const float NestMeshLiftY = 0.09f;
        public const float TreeTrunkBaseRadiusMesh = 0.44f;
        public const float TreeTrunkTopRadiusMesh = 0.11f;
        public static float TreeTrunkCollisionRadiusWorld => TreeTrunkBaseRadiusMesh * MeshScale;

        public static void NestBranchMeshPoint(float distAlongBranch, out float tx, out float ty, out float tz)
        {
            float[] m = _matAcc;
            MatIdentity(m);
            MatMulRight(m, MatTranslate(0f, TreeBranchAttachY, 0f));
            MatMulRight(m, MatRotY(NestBranchYawDeg));
            MatMulRight(m, MatRotX(NestBranchPitchDeg));
            MatTransformPoint(m, 0f, distAlongBranch, 0f, out tx, out ty, out tz);
        }

        private static readonly float[] _matAcc = new float[16];
        private static readonly float[] _matOp = new float[16];
        private static readonly float[] _matTmp = new float[16];
        private static void MatIdentity(float[] m)
        {
            for (int i = 0; i < 16; i++)
                m[i] = 0f;
            m[0] = m[5] = m[10] = m[15] = 1f;
        }

        private static void MatMulRight(float[] a, float[] b)
        {
            float[] tmp = _matTmp;
            for (int c = 0; c < 4; c++)
            {
                for (int r = 0; r < 4; r++)
                {
                    tmp[c * 4 + r] = a[0 * 4 + r] * b[c * 4 + 0] + a[1 * 4 + r] * b[c * 4 + 1] + a[2 * 4 + r] * b[c * 4 + 2] + a[3 * 4 + r] * b[c * 4 + 3];
                }
            }

            for (int i = 0; i < 16; i++)
                a[i] = tmp[i];
        }

        private static void MatTransformPoint(float[] m, float x, float y, float z, out float ox, out float oy, out float oz)
        {
            ox = m[0] * x + m[4] * y + m[8] * z + m[12];
            oy = m[1] * x + m[5] * y + m[9] * z + m[13];
            oz = m[2] * x + m[6] * y + m[10] * z + m[14];
        }

        private static float[] MatRotX(float deg)
        {
            float[] dst = _matOp;
            float c = CosDeg(deg);
            float s = SinDeg(deg);
            MatIdentity(dst);
            dst[5] = c;
            dst[6] = s;
            dst[9] = -s;
            dst[10] = c;
            return dst;
        }

        private static float[] MatRotY(float deg)
        {
            float[] dst = _matOp;
            float c = CosDeg(deg);
            float s = SinDeg(deg);
            MatIdentity(dst);
            dst[0] = c;
            dst[2] = -s;
            dst[8] = s;
            dst[10] = c;
            return dst;
        }

        private static float[] MatTranslate(float tx, float ty, float tz)
        {
            float[] dst = _matOp;
            MatIdentity(dst);
            dst[12] = tx;
            dst[13] = ty;
            dst[14] = tz;
            return dst;
        }

        private static float CosDeg(float d) => (float)Math.Cos(d * (Math.PI / 180.0));
        private static float SinDeg(float d) => (float)Math.Sin(d * (Math.PI / 180.0));
    }
}