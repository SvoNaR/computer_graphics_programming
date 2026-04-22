using System.Collections.Generic;
using System.Drawing;

namespace project_PRI122_Smirnov
{
    public sealed class DragonCurve
    {
        public List<PointF> BuildPolyline(int order, float stepLength)
        {
            var turns = BuildTurnSequence(order);
            var pts = new List<PointF>
            {
                new PointF(0, 0)
            };
            double x = 0, y = 0, ang = 0;
            foreach (int t in turns)
            {
                ang += t * System.Math.PI / 2;
                x += stepLength * System.Math.Cos(ang);
                y += stepLength * System.Math.Sin(ang);
                pts.Add(new PointF((float)x, (float)y));
            }

            return pts;
        }

        private static List<int> BuildTurnSequence(int order)
        {
            if (order <= 0)
                return new List<int>();
            var prev = BuildTurnSequence(order - 1);
            var result = new List<int>(prev.Count * 2 + 1);
            result.AddRange(prev);
            result.Add(1);
            for (int i = prev.Count - 1; i >= 0; i--)
                result.Add(-prev[i]);
            return result;
        }
    }
}