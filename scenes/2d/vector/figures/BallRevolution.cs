using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class BallRevolution
    {
        private float _spin;
        private const int MeridianSteps = 32;

        public void Update(float deltaSeconds)
        {
            _spin += deltaSeconds * 2.1f;
        }

        public void Reset()
        {
            _spin = 0f;
        }

        public void Draw(float scaleX, float scaleY, float offsetX, float offsetY)
        {
            BallSplines.Create(out CubicSpline splineR, out CubicSpline splineY);
            float cx = Layout2D.BallCx;
            float cy = Layout2D.BallCy;
            float sc = Layout2D.BallScale;
            float ca = (float)Math.Cos(_spin);
            Gl.glPushMatrix();
            Gl.glTranslatef(offsetX, offsetY, 0f);
            Gl.glScalef(scaleX, scaleY, 1f);
            Gl.glTranslatef(cx, cy, 0f);
            Gl.glBegin(Gl.GL_TRIANGLE_STRIP);
            for (int i = 0; i <= MeridianSteps; i++)
            {
                float t = i / (float)MeridianSteps;
                float r0 = Math.Max(0f, splineR.Evaluate(t)) * sc;
                float y0 = splineY.Evaluate(t) * sc;
                float yc = y0 - 1f * sc;
                for (int sgn = 1; sgn >= -1; sgn -= 2)
                {
                    float xw = sgn * r0;
                    float xr = xw * ca;
                    float side = sgn > 0 ? 1f : 0.35f;
                    Gl.glColor3f(
                        Palette.BucketVioletR * side + Palette.BucketVioletDeepR * (1f - side),
                        Palette.BucketVioletG * side + Palette.BucketVioletDeepG * (1f - side),
                        Palette.BucketVioletB * side + Palette.BucketVioletDeepB * (1f - side));
                    Gl.glVertex2f(xr, yc);
                }
            }

            Gl.glEnd();
            Gl.glPopMatrix();
        }
    }
}
