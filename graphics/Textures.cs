using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class Textures
    {
        private static readonly TexLoader Loader = new TexLoader();
        private static readonly RgbaBlur CpuBlur = new RgbaBlur();
        private const int CpuBlurRadius = 2;
        private static bool _initialized;
        private static bool _cpuBlurAllTexturesEnabled;

        public static int Grass { get; private set; } = -1;
        public static int Sand { get; private set; } = -1;
        public static int Plank { get; private set; } = -1;
        public static int Roof { get; private set; } = -1;
        public static int Wood { get; private set; } = -1;
        public static int Foliage { get; private set; } = -1;
        public static int Metal { get; private set; } = -1;
        public static int Bark { get; private set; } = -1;

        public static bool CpuBlurAllTexturesEnabled => _cpuBlurAllTexturesEnabled;

        public static void SetCpuBlurAllTexturesEnabled(bool enabled)
        {
            if (_cpuBlurAllTexturesEnabled == enabled)
                return;
            _cpuBlurAllTexturesEnabled = enabled;
            if (_initialized)
                ReloadAllTexturesFromDisk();
        }

        public static void EnsureInitialized()
        {
            if (_initialized)
                return;
            _initialized = true;
            LoadAllTextureSlots();
        }

        private static void ReloadAllTexturesFromDisk()
        {
            Grass = ReleaseGlTexture(Grass);
            Sand = ReleaseGlTexture(Sand);
            Plank = ReleaseGlTexture(Plank);
            Roof = ReleaseGlTexture(Roof);
            Wood = ReleaseGlTexture(Wood);
            Foliage = ReleaseGlTexture(Foliage);
            Metal = ReleaseGlTexture(Metal);
            Bark = ReleaseGlTexture(Bark);
            LoadAllTextureSlots();
        }

        private static int ReleaseGlTexture(int id)
        {
            if (id < 0)
                return -1;
            int[] del = { id };
            Gl.glDeleteTextures(1, del);
            return -1;
        }

        private static void LoadAllTextureSlots()
        {
            TryLoadWithOptionalCpuBlur("grass.jpg", true, out int g);
            Grass = g;
            TryLoadWithOptionalCpuBlur("sand.jpg", true, out int s);
            Sand = s;
            TryLoadWithOptionalCpuBlur("plank.jpg", true, out int p);
            Plank = p;
            TryLoadWithOptionalCpuBlur("roof.jpg", true, out int r);
            Roof = r;
            TryLoadWithOptionalCpuBlur("wood2.jpg", true, out int w);
            Wood = w;
            TryLoadWithOptionalCpuBlur("foliage.jpg", true, out int f);
            Foliage = f;
            TryLoadWithOptionalCpuBlur("metal.jpg", true, out int m);
            Metal = m;
            TryLoadWithOptionalCpuBlur("tree_bark.png", true, out int bk);
            Bark = bk;
        }

        private static void TryLoadWithOptionalCpuBlur(string fileName, bool repeat, out int id)
        {
            id = -1;
            string path = ResolveTexturePath(fileName);
            if (path == null)
                return;
            if (!_cpuBlurAllTexturesEnabled)
            {
                Loader.TryLoadTexture(path, out id, repeat);
                return;
            }

            try
            {
                id = Loader.LoadTexture(path, repeat, (rgba, w, h) =>
                {
                    CpuBlur.Apply(rgba, w, h, CpuBlurRadius);
                    return rgba;
                });
            }
            catch
            {
                Loader.TryLoadTexture(path, out id, repeat);
            }
        }

        public static void RestoreSamplerState()
        {
            if (!_initialized)
                return;
            ApplyRepeatSampler(Grass);
            ApplyRepeatSampler(Sand);
            ApplyRepeatSampler(Plank);
            ApplyRepeatSampler(Roof);
            ApplyRepeatSampler(Wood);
            ApplyRepeatSampler(Foliage);
            ApplyRepeatSampler(Metal);
            ApplyRepeatSampler(Bark);
        }

        private static void ApplyRepeatSampler(int id)
        {
            if (id < 0)
                return;
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, id);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_REPEAT);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_REPEAT);
        }

        private static string ResolveTexturePath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory ?? ".";
            string[] candidates =
            {
                Path.GetFullPath(Path.Combine(baseDir, "assets", "textures", fileName)),
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "assets", "textures", fileName)),
                Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "assets", "textures", fileName)),
            };
            foreach (string p in candidates)
            {
                if (File.Exists(p))
                    return p;
            }

            return null;
        }

        public sealed class TexLoader
        {
            public bool TryLoadTexture(string texturePath, out int textureId, bool repeat = false, Func<byte[], int, int, byte[]> postProcess = null)
            {
                textureId = -1;
                try
                {
                    textureId = LoadTexture(texturePath, repeat, postProcess);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public int LoadTexture(string texturePath, bool repeat = false, Func<byte[], int, int, byte[]> postProcess = null)
            {
                if (!File.Exists(texturePath))
                    throw new FileNotFoundException("Texture file not found.", texturePath);
                using (var source = new Bitmap(texturePath))
                using (var bitmap = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb))
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.DrawImage(source, 0, 0, source.Width, source.Height);
                    var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
                    var data = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                    try
                    {
                        int width = bitmap.Width;
                        int height = bitmap.Height;
                        int stride = data.Stride;
                        int strideAbs = Math.Abs(stride);
                        byte[] bgra = new byte[strideAbs * height];
                        Marshal.Copy(data.Scan0, bgra, 0, bgra.Length);
                        byte[] rgba = new byte[width * height * 4];
                        for (int y = 0; y < height; y++)
                        {
                            int srcRow = y * strideAbs;
                            int dstRow = y * width * 4;
                            for (int x = 0; x < width; x++)
                            {
                                int s = srcRow + x * 4;
                                int d = dstRow + x * 4;
                                rgba[d + 0] = bgra[s + 2];
                                rgba[d + 1] = bgra[s + 1];
                                rgba[d + 2] = bgra[s + 0];
                                rgba[d + 3] = bgra[s + 3];
                            }
                        }

                        if (postProcess != null)
                            rgba = postProcess(rgba, width, height);
                        return UploadTexture(rgba, width, height, repeat);
                    }
                    finally
                    {
                        bitmap.UnlockBits(data);
                    }
                }
            }

            private static bool IsPowerOfTwo(int n) => n > 0 && (n & (n - 1)) == 0;

            private static int NextPowerOfTwo(int n)
            {
                int p = 1;
                while (p < n)
                    p <<= 1;
                return p;
            }

            private static byte[] ResizeRgbaNearest(byte[] src, int sw, int sh, int dw, int dh)
            {
                var dst = new byte[dw * dh * 4];
                for (int y = 0; y < dh; y++)
                {
                    int sy = (int)((long)y * sh / dh);
                    if (sy >= sh)
                        sy = sh - 1;
                    for (int x = 0; x < dw; x++)
                    {
                        int sx = (int)((long)x * sw / dw);
                        if (sx >= sw)
                            sx = sw - 1;
                        int si = (sy * sw + sx) * 4;
                        int di = (y * dw + x) * 4;
                        Buffer.BlockCopy(src, si, dst, di, 4);
                    }
                }

                return dst;
            }

            private static int UploadTexture(byte[] data, int width, int height, bool repeat)
            {
                if (repeat && (!IsPowerOfTwo(width) || !IsPowerOfTwo(height)))
                {
                    int nw = NextPowerOfTwo(width);
                    int nh = NextPowerOfTwo(height);
                    data = ResizeRgbaNearest(data, width, height, nw, nh);
                    width = nw;
                    height = nh;
                }

                int[] ids = new int[1];
                Gl.glGenTextures(1, ids);
                int id = ids[0];
                int wrap = repeat ? Gl.GL_REPEAT : Gl.GL_CLAMP;
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, id);
                Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
                Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
                Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, wrap);
                Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, wrap);
                GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
                try
                {
                    Gl.glTexImage2D(Gl.GL_TEXTURE_2D, 0, Gl.GL_RGBA, width, height, 0, Gl.GL_RGBA, Gl.GL_UNSIGNED_BYTE, handle.AddrOfPinnedObject());
                }
                finally
                {
                    handle.Free();
                }

                return id;
            }
        }
    }
}
