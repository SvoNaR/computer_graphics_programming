using System;

namespace project_PRI122_Smirnov
{
    public static class CollideXZ
    {
        public static void PushCircle(float cx, float cz, float obstacleR, ref float px, ref float pz, float pr)
        {
            _ = TryPushCircle(cx, cz, obstacleR, ref px, ref pz, pr);
        }

        public static bool TryPushCircle(float cx, float cz, float obstacleR, ref float px, ref float pz, float pr)
        {
            float dx = px - cx;
            float dz = pz - cz;
            float d = (float)Math.Sqrt(dx * dx + dz * dz);
            float minD = obstacleR + pr;
            if (d < minD && d > 1e-4f)
            {
                float nx = dx / d;
                float nz = dz / d;
                px = cx + nx * minD;
                pz = cz + nz * minD;
                return true;
            }

            return false;
        }

        public static void PushAabb(float ax, float az, float hw, float hd, ref float px, ref float pz, float pr)
        {
            _ = TryPushAabb(ax, az, hw, hd, ref px, ref pz, pr);
        }

        public static bool TryPushAabb(float ax, float az, float hw, float hd, ref float px, ref float pz, float pr)
        {
            float ox = px, oz = pz;
            PushAabbCore(ax, az, hw, hd, ref px, ref pz, pr);
            float rdx = px - ox, rdz = pz - oz;
            return rdx * rdx + rdz * rdz > 1e-8f;
        }

        private static void PushAabbCore(float ax, float az, float hw, float hd, ref float px, ref float pz, float pr)
        {
            float lx = ax - hw * 0.5f;
            float rx = ax + hw * 0.5f;
            float lz = az - hd * 0.5f;
            float rz = az + hd * 0.5f;
            float qx = Math.Max(lx, Math.Min(px, rx));
            float qz = Math.Max(lz, Math.Min(pz, rz));
            float dx = px - qx;
            float dz = pz - qz;
            float d = (float)Math.Sqrt(dx * dx + dz * dz);
            if (d < pr && d > 1e-5f)
            {
                float nx = dx / d;
                float nz = dz / d;
                px = qx + nx * pr;
                pz = qz + nz * pr;
            }
            else if (px >= lx && px <= rx && pz >= lz && pz <= rz)
            {
                float dl = px - lx, dr = rx - px, db = pz - lz, dt = rz - pz;
                if (dl <= dr && dl <= db && dl <= dt)
                    px = lx - pr;
                else if (dr <= db && dr <= dt)
                    px = rx + pr;
                else if (db <= dt)
                    pz = lz - pr;
                else
                    pz = rz + pr;
            }
        }

        public static bool TryPushSandboxRing(ref float px, ref float pz, float pr)
        {
            float cx = SandboxObject.CenterX;
            float cz = SandboxObject.CenterZ;
            float rIn = SandboxObject.SandRadius;
            float rOut = SandboxObject.OuterRadius;
            float dx = px - cx;
            float dz = pz - cz;
            float d = (float)Math.Sqrt(dx * dx + dz * dz);
            if (d < 1e-6f)
                return false;
            float nx = dx / d;
            float nz = dz / d;
            bool fullyInSand = d + pr <= rIn + 1e-3f;
            bool fullyOutside = d - pr >= rOut - 1e-3f;
            if (fullyInSand || fullyOutside)
                return false;
            if (d < rIn && d + pr > rIn)
            {
                float t = rIn - pr;
                px = cx + nx * t;
                pz = cz + nz * t;
                return true;
            }

            if (d > rOut && d - pr < rOut)
            {
                float t = rOut + pr;
                px = cx + nx * t;
                pz = cz + nz * t;
                return true;
            }

            float toIn = Math.Abs(d - (rIn - pr));
            float toOut = Math.Abs((rOut + pr) - d);
            if (toIn < toOut)
            {
                px = cx + nx * (rIn - pr);
                pz = cz + nz * (rIn - pr);
            }
            else
            {
                px = cx + nx * (rOut + pr);
                pz = cz + nz * (rOut + pr);
            }

            return true;
        }
    }
}