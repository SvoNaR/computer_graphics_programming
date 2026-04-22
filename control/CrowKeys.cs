using System.Windows.Forms;

namespace project_PRI122_Smirnov
{
    internal static class CrowKeys
    {
        public static bool AnyManualKeyDown =>
            KeyState.IsKeyDown(Keys.I) || KeyState.IsKeyDown(Keys.K) ||
            KeyState.IsKeyDown(Keys.J) || KeyState.IsKeyDown(Keys.L) ||
            KeyState.IsKeyDown(Keys.U) || KeyState.IsKeyDown(Keys.M);

        public static void ReadManualSteering(out float fx, out float fz, out float fy)
        {
            fx = 0f;
            fz = 0f;
            fy = 0f;
            if (KeyState.IsKeyDown(Keys.I))
                fz -= 1f;
            if (KeyState.IsKeyDown(Keys.K))
                fz += 1f;
            if (KeyState.IsKeyDown(Keys.J))
                fx -= 1f;
            if (KeyState.IsKeyDown(Keys.L))
                fx += 1f;
            if (KeyState.IsKeyDown(Keys.U))
                fy += 1f;
            if (KeyState.IsKeyDown(Keys.M))
                fy -= 1f;
            float h = (float)System.Math.Sqrt(fx * fx + fz * fz);
            if (h > 1e-3f)
            {
                fx /= h;
                fz /= h;
            }
        }
    }
}
