using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class LatheMesh
    {
        public static void DrawQuadStripMesh(float[] knotR, float[] knotY, int stepsCurve, int stepsAngle, float scale)
        {
            var splineR = new CubicSpline(knotR);
            var splineY = new CubicSpline(knotY);
            var xs = new float[stepsCurve + 1, stepsAngle + 1];
            var ys = new float[stepsCurve + 1, stepsAngle + 1];
            var zs = new float[stepsCurve + 1, stepsAngle + 1];
            for (int i = 0; i <= stepsCurve; i++)
            {
                float t = i / (float)stepsCurve;
                float bx = Math.Max(0f, splineR.Evaluate(t)) * scale;
                float by = Math.Max(0f, splineY.Evaluate(t)) * scale;
                for (int j = 0; j <= stepsAngle; j++)
                {
                    float a = (float)(j * 2.0 * Math.PI / stepsAngle);
                    float ca = (float)Math.Cos(a);
                    float sa = (float)Math.Sin(a);
                    xs[i, j] = bx * ca;
                    ys[i, j] = by;
                    zs[i, j] = bx * sa;
                }
            }

            for (int i = 0; i < stepsCurve; i++)
            {
                Gl.glBegin(Gl.GL_QUAD_STRIP);
                for (int j = 0; j <= stepsAngle; j++)
                {
                    int i0 = i;
                    int i1 = i + 1;
                    float x0 = xs[i0, j], y0 = ys[i0, j], z0 = zs[i0, j];
                    float x1 = xs[i1, j], y1 = ys[i1, j], z1 = zs[i1, j];
                    float nx = x1 - x0;
                    float ny = y1 - y0;
                    float nz = z1 - z0;
                    float len = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
                    if (len > 1e-4f)
                    {
                        nx /= len;
                        ny /= len;
                        nz /= len;
                    }

                    Gl.glNormal3f(nx, ny, nz);
                    Gl.glVertex3f(x0, y0, z0);
                    Gl.glVertex3f(x1, y1, z1);
                }

                Gl.glEnd();
            }
        }
    }
}