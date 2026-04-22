using System;

namespace project_PRI122_Smirnov
{
    public sealed class RgbaBlur : IBlurRgba
    {
        public void Apply(byte[] rgba, int width, int height, int radius)
        {
            if (rgba == null || width < 1 || height < 1 || radius < 1)
                return;
            int r = Math.Min(radius, 8);
            int n = r * 2 + 1;
            float sigma = r * 0.5f + 0.35f;
            var kernel = new float[n];
            float ksum = 0f;
            for (int i = 0; i < n; i++)
            {
                float x = i - r;
                float v = (float)Math.Exp(-(x * x) / (2f * sigma * sigma));
                kernel[i] = v;
                ksum += v;
            }

            for (int i = 0; i < n; i++)
                kernel[i] /= ksum;
            var src = new byte[rgba.Length];
            Array.Copy(rgba, src, rgba.Length);
            var horiz = new float[rgba.Length];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float cr = 0f, cg = 0f, cb = 0f, ca = 0f;
                    for (int ki = 0; ki < n; ki++)
                    {
                        int xx = x + ki - r;
                        if (xx < 0)
                            xx = 0;
                        else if (xx >= width)
                            xx = width - 1;
                        int idx = (y * width + xx) * 4;
                        float wk = kernel[ki];
                        cr += src[idx] * wk;
                        cg += src[idx + 1] * wk;
                        cb += src[idx + 2] * wk;
                        ca += src[idx + 3] * wk;
                    }

                    int o = (y * width + x) * 4;
                    horiz[o] = cr;
                    horiz[o + 1] = cg;
                    horiz[o + 2] = cb;
                    horiz[o + 3] = ca;
                }
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float cr = 0f, cg = 0f, cb = 0f, ca = 0f;
                    for (int ki = 0; ki < n; ki++)
                    {
                        int yy = y + ki - r;
                        if (yy < 0)
                            yy = 0;
                        else if (yy >= height)
                            yy = height - 1;
                        int idx = (yy * width + x) * 4;
                        float wk = kernel[ki];
                        cr += horiz[idx] * wk;
                        cg += horiz[idx + 1] * wk;
                        cb += horiz[idx + 2] * wk;
                        ca += horiz[idx + 3] * wk;
                    }

                    int o = (y * width + x) * 4;
                    rgba[o] = ToByte(cr);
                    rgba[o + 1] = ToByte(cg);
                    rgba[o + 2] = ToByte(cb);
                    rgba[o + 3] = ToByte(ca);
                }
            }
        }

        private static byte ToByte(float v)
        {
            if (v < 0f)
                return 0;
            if (v > 255f)
                return 255;
            return (byte)(v + 0.5f);
        }
    }
}
