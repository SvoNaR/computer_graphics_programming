using System;

namespace project_PRI122_Smirnov
{
    public static class BallSplines
    {
        public static void Create(out CubicSpline meridianRadius, out CubicSpline meridianHeight)
        {
            var yk = new[]
            {
                0f,
                0.4f,
                0.8f,
                1f,
                1.2f,
                1.6f,
                2f
            };
            var rk = new float[yk.Length];
            for (int i = 0; i < yk.Length; i++)
            {
                float c = yk[i] - 1f;
                rk[i] = (float)Math.Sqrt(Math.Max(0f, 1f - c * c));
            }

            meridianRadius = new CubicSpline(rk);
            meridianHeight = new CubicSpline(yk);
        }
    }
}
