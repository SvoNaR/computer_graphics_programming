using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class FlyCamera
    {
        private float _yaw;
        private float _pitch;
        private const float MaxPitch = 1.52f;
        private const float MouseSensitivity = 0.0022f;
        public float X { get; set; }
        public float Y { get; set; } = 4f;
        public float Z { get; set; } = 18f;
        public bool UsePerspective { get; set; } = true;
        public float SceneMinX { get; set; } = -45f;
        public float SceneMaxX { get; set; } = 45f;
        public float SceneMinZ { get; set; } = -45f;
        public float SceneMaxZ { get; set; } = 45f;
        public float SceneMinY { get; set; } = 1.2f;
        public float SceneMaxY { get; set; } = 42f;

        public void ApplyProjection(int width, int height)
        {
            if (height <= 0)
                height = 1;
            double aspect = (double)width / height;
            if (UsePerspective)
                Glu.gluPerspective(58.0, aspect, 0.12, 420.0);
            else
            {
                double scale = 9.0;
                Gl.glOrtho(-scale * aspect, scale * aspect, -scale, scale, -220.0, 220.0);
            }
        }

        public void LoadViewMatrix()
        {
            float lx = X + (float)(Math.Cos(_pitch) * Math.Sin(_yaw));
            float ly = Y + (float)Math.Sin(_pitch);
            float lz = Z + (float)(Math.Cos(_pitch) * -Math.Cos(_yaw));
            Glu.gluLookAt(X, Y, Z, lx, ly, lz, 0, 1, 0);
        }

        public void AddLookDelta(float deltaPixelsX, float deltaPixelsY)
        {
            _yaw += deltaPixelsX * MouseSensitivity;
            _pitch -= deltaPixelsY * MouseSensitivity;
            if (_pitch > MaxPitch)
                _pitch = MaxPitch;
            if (_pitch < -MaxPitch)
                _pitch = -MaxPitch;
        }

        public void MoveAlongView(float forward, float right, float up, float scale)
        {
            float fx = (float)(Math.Cos(_pitch) * Math.Sin(_yaw));
            float fy = (float)Math.Sin(_pitch);
            float fz = (float)(Math.Cos(_pitch) * -Math.Cos(_yaw));
            float rx = (float)Math.Sin(_yaw - Math.PI / 2);
            float rz = (float)-Math.Cos(_yaw - Math.PI / 2);
            X += fx * forward * scale + rx * right * scale;
            Y += fy * forward * scale + up * scale;
            Z += fz * forward * scale + rz * right * scale;
            Clamp();
        }

        public void ZoomAlongView(float amount)
        {
            MoveAlongView(amount, 0, 0, 1f);
        }

        private void Clamp()
        {
            if (X < SceneMinX)
                X = SceneMinX;
            if (X > SceneMaxX)
                X = SceneMaxX;
            if (Z < SceneMinZ)
                Z = SceneMinZ;
            if (Z > SceneMaxZ)
                Z = SceneMaxZ;
            if (Y < SceneMinY)
                Y = SceneMinY;
            if (Y > SceneMaxY)
                Y = SceneMaxY;
        }

        public void ResetDefault()
        {
            X = 0;
            Y = 4f;
            Z = 18f;
            _yaw = 0;
            _pitch = 0;
        }

        public void ApplyScene3DFraming()
        {
            X = -11.2f;
            Y = 14.2f;
            Z = 22.5f;
            SetLookToward(2.2f, 1.35f, -1.8f);
        }

        public void SetLookToward(float tx, float ty, float tz)
        {
            float dx = tx - X;
            float dy = ty - Y;
            float dz = tz - Z;
            float len = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
            if (len < 1e-3f)
                return;
            float inv = 1f / len;
            float nx = dx * inv;
            float ny = dy * inv;
            float nz = dz * inv;
            _pitch = (float)Math.Asin(Math.Max(-1f, Math.Min(1f, ny)));
            _yaw = (float)Math.Atan2(nx, -nz);
        }
    }
}