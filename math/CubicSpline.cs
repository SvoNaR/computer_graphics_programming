using System;

namespace project_PRI122_Smirnov
{
    public sealed class CubicSpline
    {
        private readonly float[] _x;
        private readonly float[] _y;
        private readonly float[] _h;
        private readonly float[] _m;
        public CubicSpline(float[] valuesAtUniformKnots)
        {
            if (valuesAtUniformKnots == null || valuesAtUniformKnots.Length < 2)
                throw new ArgumentException("At least two values required.", nameof(valuesAtUniformKnots));
            int n = valuesAtUniformKnots.Length;
            _x = new float[n];
            _y = (float[])valuesAtUniformKnots.Clone();
            for (int i = 0; i < n; i++)
                _x[i] = i / (float)(n - 1);
            _h = new float[n - 1];
            for (int i = 0; i < n - 1; i++)
                _h[i] = _x[i + 1] - _x[i];
            _m = new float[n];
            if (n == 2)
            {
                _m[0] = _m[1] = 0f;
                return;
            }

            int k = n - 2;
            var a = new float[k];
            var b = new float[k];
            var c = new float[k];
            var d = new float[k];
            for (int i = 0; i < k; i++)
            {
                int j = i + 1;
                if (i > 0)
                    a[i] = _h[j - 1];
                b[i] = 2f * (_h[j - 1] + _h[j]);
                if (i < k - 1)
                    c[i] = _h[j];
                d[i] = 6f * ((_y[j + 1] - _y[j]) / _h[j] - (_y[j] - _y[j - 1]) / _h[j - 1]);
            }

            a[0] = 0f;
            c[k - 1] = 0f;
            for (int i = 1; i < k; i++)
            {
                float w = a[i] / b[i - 1];
                b[i] -= w * c[i - 1];
                d[i] -= w * d[i - 1];
            }

            var u = new float[k];
            u[k - 1] = d[k - 1] / b[k - 1];
            for (int i = k - 2; i >= 0; i--)
                u[i] = (d[i] - c[i] * u[i + 1]) / b[i];
            _m[0] = 0f;
            _m[n - 1] = 0f;
            for (int i = 0; i < k; i++)
                _m[i + 1] = u[i];
        }

        public float Evaluate(float t)
        {
            if (_x.Length == 0)
                return 0f;
            if (_x.Length == 1)
                return _y[0];
            if (t <= _x[0])
                return SegmentValue(0, t);
            if (t >= _x[_x.Length - 1])
                return SegmentValue(_x.Length - 2, t);
            int lo = 0, hi = _x.Length - 1;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (t < _x[mid])
                    hi = mid;
                else
                    lo = mid;
            }

            return SegmentValue(lo, t);
        }

        private float SegmentValue(int i, float t)
        {
            float hi = _h[i];
            if (hi < 1e-12f)
                return _y[i];
            float dx1 = _x[i + 1] - t;
            float dx2 = t - _x[i];
            float a = _m[i] * dx1 * dx1 * dx1 + _m[i + 1] * dx2 * dx2 * dx2;
            a /= 6f * hi;
            float b = (_y[i] - _m[i] * hi * hi / 6f) * dx1 / hi;
            float c = (_y[i + 1] - _m[i + 1] * hi * hi / 6f) * dx2 / hi;
            return a + b + c;
        }
    }
}