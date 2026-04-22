using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class Particles3D
    {
        private const byte KindSand = 0;
        private const byte KindFeather = 1;
        private const byte KindLeaf = 2;
        private const int Count = 400;
        private readonly float[] _x = new float[Count];
        private readonly float[] _y = new float[Count];
        private readonly float[] _z = new float[Count];
        private readonly float[] _vx = new float[Count];
        private readonly float[] _vy = new float[Count];
        private readonly float[] _vz = new float[Count];
        private readonly float[] _life = new float[Count];
        private readonly float[] _maxLife = new float[Count];
        private readonly float[] _age = new float[Count];
        private readonly float[] _sandWarmth = new float[Count];
        private readonly byte[] _kind = new byte[Count];
        private readonly Random _rng = new Random(42);
        private float _sandEmitCarry;
        private float _leafEmitCarry;
        private const float LeafSpawnPerSecond = 7.2f;
        public Particles3D()
        {
            for (int i = 0; i < Count; i++)
                _life[i] = 0f;
        }

        public void BurstFeathers(float x, float y, float z, int amount)
        {
            for (int k = 0; k < amount; k++)
                SpawnOne(x, y, z, KindFeather);
        }

        public void EmitSandDust(float x, float y, float z, float rate, float dt)
        {
            _sandEmitCarry += rate * dt;
            int n = (int)_sandEmitCarry;
            _sandEmitCarry -= n;
            for (int k = 0; k < n; k++)
            {
                float spread = 0.38f + (float)_rng.NextDouble() * 0.22f;
                SpawnOne(
                    x + (float)(_rng.NextDouble() - 0.5) * spread,
                    y + (float)(_rng.NextDouble() * 0.06f),
                    z + (float)(_rng.NextDouble() - 0.5) * spread,
                    KindSand);
            }
        }

        public void Update(float dt, float treeX, float treeZ, float windPhase)
        {
            for (int i = 0; i < Count; i++)
            {
                if (_life[i] <= 0f)
                    continue;
                _life[i] -= dt;
                _age[i] += dt;
                _x[i] += _vx[i] * dt;
                _y[i] += _vy[i] * dt;
                _z[i] += _vz[i] * dt;
                if (_kind[i] == KindSand)
                {
                    _vy[i] -= 1.05f * dt;
                    _vx[i] *= 1f - 0.35f * dt;
                    _vz[i] *= 1f - 0.35f * dt;
                }
                else if (_kind[i] == KindLeaf)
                {
                    _vy[i] -= 0.36f * dt;
                    float flutter = (float)Math.Sin(windPhase * 2.35f + i * 0.47f);
                    _vx[i] += (0.26f * (float)Math.Sin(windPhase * 0.88f + i * 0.09f) + flutter * 0.22f) * dt;
                    _vz[i] += (0.22f * (float)Math.Cos(windPhase * 0.72f + i * 0.11f) + flutter * 0.19f) * dt;
                    _vx[i] *= 1f - 0.14f * dt;
                    _vz[i] *= 1f - 0.14f * dt;
                }
                else
                    _vy[i] -= 0.35f * dt;

                float floorY = _kind[i] == KindSand ? 0.02f : 0.04f;
                if (_y[i] < floorY)
                {
                    _y[i] = floorY;
                    if (_kind[i] == KindSand)
                    {
                        _vy[i] *= -0.08f;
                        _vx[i] *= 0.72f;
                        _vz[i] *= 0.72f;
                        _life[i] -= dt * 1.35f;
                    }
                    else if (_kind[i] == KindLeaf)
                    {
                        _vy[i] = 0f;
                        _vx[i] *= 0.88f;
                        _vz[i] *= 0.88f;
                        _life[i] -= dt * 2.8f;
                    }
                    else
                    {
                        _vy[i] *= -0.15f;
                        _vx[i] *= 0.86f;
                        _vz[i] *= 0.86f;
                    }
                }
            }

            float groundAtTree = GroundObject.SampleTerrainHeight(treeX, treeZ, Layout3D.GroundHalf);
            float m = Layout3D.MeshScale;
            float crownY0 = groundAtTree + m * (Layout3D.TreeTrunkTopMeshY + 0.18f);
            float crownY1 = groundAtTree + m * (Layout3D.TreeTrunkTopMeshY + 1.48f);
            _leafEmitCarry += LeafSpawnPerSecond * dt;
            int leafSpawn = (int)_leafEmitCarry;
            _leafEmitCarry -= leafSpawn;
            for (int k = 0; k < leafSpawn; k++)
                SpawnAutumnLeaf(treeX, treeZ, crownY0, crownY1);
        }

        private void SpawnAutumnLeaf(float treeX, float treeZ, float yMin, float yMax)
        {
            double a = _rng.NextDouble() * Math.PI * 2;
            double rr = Math.Sqrt(_rng.NextDouble()) * (2.05f * Layout3D.MeshScale);
            float x = treeX + (float)(rr * Math.Cos(a));
            float z = treeZ + (float)(rr * Math.Sin(a));
            float y = yMin + (float)_rng.NextDouble() * (yMax - yMin);
            SpawnOne(x, y, z, KindLeaf);
        }

        public void Draw()
        {
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glEnable(Gl.GL_POINT_SMOOTH);
            Gl.glHint(Gl.GL_POINT_SMOOTH_HINT, Gl.GL_NICEST);
            DrawPoints(KindFeather, 3.2f, i =>
            {
                float a = Math.Min(1f, _life[i] * 1.8f);
                return (
                    Palette.CrowAccentR * 0.95f,
                    Palette.CrowAccentG * 0.95f,
                    Palette.CrowAccentB * 0.9f,
                    a * 0.65f);
            });
            DrawPoints(KindSand, 4.1f, i =>
            {
                float birth = Math.Min(1f, _age[i] * 7.5f);
                float tail = _maxLife[i] > 1e-4f ? Math.Min(1f, _life[i] / (_maxLife[i] * 0.28f)) : 1f;
                float a = birth * tail;
                float w = _sandWarmth[i];
                return (
                    Palette.LightOchreR * (1f - w) + Palette.BaseOchreR * w,
                    Palette.LightOchreG * (1f - w) + Palette.BaseOchreG * w,
                    Palette.LightOchreB * (1f - w) + Palette.BaseOchreB * w,
                    a * 0.72f);
            });
            DrawPoints(KindLeaf, 4.6f, i =>
            {
                float birth = Math.Min(1f, _age[i] * 4.2f);
                float tail = _maxLife[i] > 1e-4f ? Math.Min(1f, _life[i] / (_maxLife[i] * 0.22f)) : 1f;
                float vis = birth * tail;
                float w = _sandWarmth[i];
                float r = Palette.CrowAccentR * (1f - w) * (1f - w) + Palette.BaseOchreR * 2f * w * (1f - w) + Palette.LightOchreR * w * w;
                float g = Palette.CrowAccentG * (1f - w) * (1f - w) + Palette.BaseOchreG * 2f * w * (1f - w) + Palette.LightOchreG * w * w;
                float b = Palette.CrowAccentB * (1f - w) * (1f - w) + Palette.BaseOchreB * 2f * w * (1f - w) + Palette.LightOchreB * w * w;
                return (r, g, b, vis * 0.78f);
            });
            Gl.glPointSize(1f);
            Gl.glDisable(Gl.GL_POINT_SMOOTH);
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glEnable(Gl.GL_LIGHTING);
        }

        private void DrawPoints(byte kind, float pointSize, Func<int, (float r, float g, float b, float a)> rgba)
        {
            Gl.glPointSize(pointSize);
            Gl.glBegin(Gl.GL_POINTS);
            for (int i = 0; i < Count; i++)
            {
                if (_life[i] <= 0f || _kind[i] != kind)
                    continue;
                var c = rgba(i);
                Gl.glColor4f(c.r, c.g, c.b, c.a);
                Gl.glVertex3f(_x[i], _y[i], _z[i]);
            }

            Gl.glEnd();
        }

        private void SpawnOne(float x, float y, float z, byte kind)
        {
            int slot = -1;
            for (int i = 0; i < Count; i++)
            {
                if (_life[i] <= 0f)
                {
                    slot = i;
                    break;
                }
            }

            if (slot < 0)
            {
                slot = _rng.Next(Count);
            }

            _kind[slot] = kind;
            _x[slot] = x;
            _y[slot] = y;
            _z[slot] = z;
            _age[slot] = 0f;
            if (kind == KindSand)
            {
                float kick = 0.42f + (float)_rng.NextDouble() * 0.55f;
                _vx[slot] = (float)(_rng.NextDouble() - 0.5) * 0.95f * kick;
                _vy[slot] = 0.08f + (float)_rng.NextDouble() * 0.42f;
                _vz[slot] = (float)(_rng.NextDouble() - 0.5) * 0.95f * kick;
                _life[slot] = 0.38f + (float)_rng.NextDouble() * 0.42f;
                _maxLife[slot] = _life[slot];
                _sandWarmth[slot] = (float)_rng.NextDouble();
            }
            else if (kind == KindFeather)
            {
                _vx[slot] = (float)(_rng.NextDouble() - 0.5) * 1.1f;
                _vy[slot] = 0.5f + (float)_rng.NextDouble() * 0.6f;
                _vz[slot] = (float)(_rng.NextDouble() - 0.5) * 1.1f;
                _life[slot] = 0.55f + (float)_rng.NextDouble() * 0.45f;
                _maxLife[slot] = _life[slot];
            }
            else
            {
                _vx[slot] = (float)(_rng.NextDouble() - 0.5) * 0.55f;
                _vy[slot] = -0.08f - (float)_rng.NextDouble() * 0.35f;
                _vz[slot] = (float)(_rng.NextDouble() - 0.5) * 0.55f;
                _life[slot] = 3.8f + (float)_rng.NextDouble() * 5.2f;
                _maxLife[slot] = _life[slot];
                _sandWarmth[slot] = (float)_rng.NextDouble();
            }
        }
    }
}