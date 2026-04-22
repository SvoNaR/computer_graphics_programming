using System;

namespace project_PRI122_Smirnov
{
    public sealed class CrowFlight
    {
        private float _phase;
        private float _wingPhase;
        private float _x;
        private float _y;
        private bool _flightEnabled = true;

        public float X => _x;
        public float Y => _y;
        public float WingPhase => _wingPhase;

        public bool FlightEnabled
        {
            get => _flightEnabled;
            set => _flightEnabled = value;
        }

        public void Reset()
        {
            _phase = 0f;
            _wingPhase = 0f;
            _x = Layout2D.CrowPerchX;
            _y = Layout2D.CrowPerchY;
        }

        public void Update(float deltaSeconds, float boyX, float boyY)
        {
            _phase += deltaSeconds;
            if (_flightEnabled)
            {
                const float cycle = 16f;
                float u = (_phase % cycle) / cycle;
                if (u < 0.32f)
                {
                    float k = u / 0.32f;
                    float px = Layout2D.CrowPerchX;
                    float py = Layout2D.CrowPerchY;
                    float cx = 105f;
                    float cy = 36f;
                    float rx = 48f;
                    float ry = 20f;
                    float ang = (float)(-Math.PI * 0.35);
                    float tx = cx + rx * (float)Math.Cos(ang);
                    float ty = cy + ry * (float)Math.Sin(ang);
                    _x = px + (tx - px) * k;
                    _y = py + (ty - py) * k;
                    _wingPhase += deltaSeconds * 11f;
                }
                else if (u < 0.78f)
                {
                    float v = (u - 0.32f) / 0.46f;
                    float ang = (float)(-Math.PI * 0.35 + v * Math.PI * 1.85);
                    float cx = 105f;
                    float cy = 36f;
                    float rx = 48f;
                    float ry = 20f;
                    _x = cx + rx * (float)Math.Cos(ang);
                    _y = cy + ry * (float)Math.Sin(ang);
                    _wingPhase += deltaSeconds * 16f;
                }
                else
                {
                    float w = (u - 0.78f) / 0.22f;
                    float cx = 105f;
                    float cy = 36f;
                    float rx = 48f;
                    float ry = 20f;
                    float angEnd = (float)(-Math.PI * 0.35 + 1.85 * Math.PI);
                    float tx = cx + rx * (float)Math.Cos(angEnd);
                    float ty = cy + ry * (float)Math.Sin(angEnd);
                    float px = Layout2D.CrowPerchX;
                    float py = Layout2D.CrowPerchY;
                    _x = tx + (px - tx) * w;
                    _y = ty + (py - ty) * w;
                    _wingPhase += deltaSeconds * 9f;
                }
            }
            else
            {
                _x = Layout2D.CrowPerchX;
                _y = Layout2D.CrowPerchY;
                _wingPhase += deltaSeconds * 4f;
            }

            if (_flightEnabled)
            {
                float dx = boyX - _x;
                float dy = boyY - _y;
                float d2 = dx * dx + dy * dy;
                if (d2 < 900f)
                {
                    float len = (float)Math.Sqrt(d2);
                    if (len > 1e-3f)
                    {
                        dx /= len;
                        dy /= len;
                        _x -= dx * deltaSeconds * 6f;
                        _y -= dy * deltaSeconds * 3f;
                    }
                }
            }
        }
    }
}
