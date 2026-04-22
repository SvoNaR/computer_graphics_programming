using System;
using System.Collections.Generic;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class HedgeObject
    {
        private static readonly float[] ClusterX;
        private static readonly float[] ClusterZ;
        private const int SphereLat = 4;
        private const int SphereLon = 5;

        static HedgeObject()
        {
            float half = Layout3D.GroundHalf;
            const float inset = 0.78f;
            const float spacing = 2.85f;
            float xmin = -half + inset;
            float xmax = half - inset;
            float zmin = -half + inset;
            float zmax = half - inset;
            var xs = new List<float>();
            var zs = new List<float>();

            void AddEdgeSouth()
            {
                for (float x = xmin; x <= xmax + 1e-3f; x += spacing)
                {
                    xs.Add(x);
                    zs.Add(zmin);
                }
            }

            void AddEdgeNorth()
            {
                for (float x = xmin; x <= xmax + 1e-3f; x += spacing)
                {
                    xs.Add(x);
                    zs.Add(zmax);
                }
            }

            void AddEdgeWest()
            {
                for (float z = zmin + spacing; z < zmax - 1e-3f; z += spacing)
                {
                    xs.Add(xmin);
                    zs.Add(z);
                }
            }

            void AddEdgeEast()
            {
                for (float z = zmin + spacing; z < zmax - 1e-3f; z += spacing)
                {
                    xs.Add(xmax);
                    zs.Add(z);
                }
            }

            AddEdgeSouth();
            AddEdgeNorth();
            AddEdgeWest();
            AddEdgeEast();
            ClusterX = xs.ToArray();
            ClusterZ = zs.ToArray();
        }

        public static void ForEachCluster(Action<float, float> onCluster)
        {
            for (int i = 0; i < ClusterX.Length; i++)
                onCluster(ClusterX[i], ClusterZ[i]);
        }

        public static void Draw()
        {
            float half = Layout3D.GroundHalf;
            float ms = Layout3D.MeshScale;
            for (int i = 0; i < ClusterX.Length; i++)
                DrawCluster(ClusterX[i], ClusterZ[i], half, ms, i);
        }

        private static void DrawCluster(float x, float z, float half, float ms, int seed)
        {
            float y = GroundObject.SampleTerrainHeight(x, z, half);
            float u0 = Hash01(seed, 3) - 0.5f;
            float u1 = Hash01(seed, 5) - 0.5f;
            float lean = (Hash01(seed, 7) - 0.5f) * 0.06f;
            float sScale = 0.94f + Hash01(seed, 11) * 0.14f;

            Gl.glPushMatrix();
            Gl.glTranslatef(x + u0 * 0.1f, y, z + u1 * 0.1f);

            float baseY = 0.02f * ms;
            float m = ms * sScale;
            Palette.GlColorBaseOchre();
            DrawBushLobe(0f + lean, baseY, 0f, 0.58f * m, 0.68f * m, 0.52f * m, 2.05f, 1.12f);
            Palette.GlColorLightOchre();
            DrawBushLobe(0.18f * m, baseY + 0.26f * m, 0.08f * m, 0.4f * m, 0.48f * m, 0.38f * m, 1.88f, 1.06f);

            Gl.glPopMatrix();
        }

        private static void DrawBushLobe(float ox, float oy, float oz, float sx, float sy, float sz, float uStretch, float vStretch)
        {
            Gl.glPushMatrix();
            Gl.glTranslatef(ox, oy, oz);
            Gl.glScalef(sx, sy, sz);
            float uRing = (float)Math.Sqrt(Math.Max(1e-6f, sx * sz));
            if (Textures.Foliage >= 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Foliage);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
                Meshes.DrawSphereLowTextured(0f, 0f, 0f, 1f, SphereLat, SphereLon, uStretch * uRing, vStretch * sy);
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }
            else
                Meshes.DrawSphereLow(0f, 0f, 0f, 1f, SphereLat, SphereLon);

            Gl.glPopMatrix();
        }

        private static float Hash01(int i, int salt)
        {
            double v = Math.Sin(i * 127.1 + salt * 311.7 + 19.2) * 43758.5453123;
            return (float)(v - Math.Floor(v));
        }
    }
}
