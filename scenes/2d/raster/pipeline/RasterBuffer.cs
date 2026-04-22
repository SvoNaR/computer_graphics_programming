using System;
using System.Runtime.InteropServices;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class RasterBuffer
    {
        public const int BufferWidth = 480;
        public const int BufferHeight = 320;
        private int _textureId = -1;
        private byte[] _pixelBuffer;
        private readonly RgbaBlur _blur = new RgbaBlur();

        public void ReleaseGl()
        {
            if (_textureId < 0)
                return;
            int[] ids = { _textureId };
            Gl.glDeleteTextures(1, ids);
            _textureId = -1;
        }

        public void PresentToViewport(Action drawSceneContent, int viewportWidth, int viewportHeight, bool blurEnabled, int blurRadius)
        {
            EnsureBuffers();
            EnsureTexture();
            Gl.glViewport(0, 0, BufferWidth, BufferHeight);
            Gl.glMatrixMode(Gl.GL_PROJECTION);
            Gl.glLoadIdentity();
            Gl.glOrtho(0, BufferWidth, BufferHeight, 0, -1, 1);
            Gl.glMatrixMode(Gl.GL_MODELVIEW);
            Gl.glLoadIdentity();
            Gl.glDisable(Gl.GL_DEPTH_TEST);
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glClearColor(
                Palette.SandBgR * 0.62f + Palette.DeepBrownR * 0.38f,
                Palette.SandBgG * 0.62f + Palette.DeepBrownG * 0.38f,
                Palette.SandBgB * 0.62f + Palette.DeepBrownB * 0.38f,
                1f);
            Gl.glClear(Gl.GL_COLOR_BUFFER_BIT);
            drawSceneContent();
            Gl.glPixelStorei(Gl.GL_PACK_ALIGNMENT, 1);
            GCHandle rh = GCHandle.Alloc(_pixelBuffer, GCHandleType.Pinned);
            try
            {
                Gl.glReadPixels(0, 0, BufferWidth, BufferHeight, Gl.GL_RGBA, Gl.GL_UNSIGNED_BYTE, rh.AddrOfPinnedObject());
            }
            finally
            {
                rh.Free();
            }

            FlipVerticalInPlace(_pixelBuffer, BufferWidth, BufferHeight);
            if (blurEnabled && blurRadius >= 1)
                _blur.Apply(_pixelBuffer, BufferWidth, BufferHeight, blurRadius);
            FlipVerticalInPlace(_pixelBuffer, BufferWidth, BufferHeight);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, _textureId);
            Gl.glPixelStorei(Gl.GL_UNPACK_ALIGNMENT, 1);
            GCHandle uh = GCHandle.Alloc(_pixelBuffer, GCHandleType.Pinned);
            try
            {
                Gl.glTexSubImage2D(Gl.GL_TEXTURE_2D, 0, 0, 0, BufferWidth, BufferHeight, Gl.GL_RGBA, Gl.GL_UNSIGNED_BYTE, uh.AddrOfPinnedObject());
            }
            finally
            {
                uh.Free();
            }

            Gl.glViewport(0, 0, Math.Max(1, viewportWidth), Math.Max(1, viewportHeight));
            Gl.glMatrixMode(Gl.GL_PROJECTION);
            Gl.glLoadIdentity();
            Gl.glOrtho(0, Math.Max(1, viewportWidth), Math.Max(1, viewportHeight), 0, -1, 1);
            Gl.glMatrixMode(Gl.GL_MODELVIEW);
            Gl.glLoadIdentity();
            Gl.glDisable(Gl.GL_DEPTH_TEST);
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, _textureId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_CLAMP);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_CLAMP);
            Gl.glColor4f(1f, 1f, 1f, 1f);
            float vw = Math.Max(1, viewportWidth);
            float vh = Math.Max(1, viewportHeight);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(0f, 1f);
            Gl.glVertex2f(0f, 0f);
            Gl.glTexCoord2f(1f, 1f);
            Gl.glVertex2f(vw, 0f);
            Gl.glTexCoord2f(1f, 0f);
            Gl.glVertex2f(vw, vh);
            Gl.glTexCoord2f(0f, 0f);
            Gl.glVertex2f(0f, vh);
            Gl.glEnd();
            Gl.glDisable(Gl.GL_TEXTURE_2D);
        }

        private void EnsureBuffers()
        {
            int n = BufferWidth * BufferHeight * 4;
            if (_pixelBuffer == null || _pixelBuffer.Length != n)
                _pixelBuffer = new byte[n];
        }

        private void EnsureTexture()
        {
            if (_textureId >= 0)
                return;
            int[] ids = new int[1];
            Gl.glGenTextures(1, ids);
            _textureId = ids[0];
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, _textureId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_CLAMP);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_CLAMP);
            EnsureBuffers();
            GCHandle h = GCHandle.Alloc(_pixelBuffer, GCHandleType.Pinned);
            try
            {
                Gl.glTexImage2D(Gl.GL_TEXTURE_2D, 0, Gl.GL_RGBA, BufferWidth, BufferHeight, 0, Gl.GL_RGBA, Gl.GL_UNSIGNED_BYTE, h.AddrOfPinnedObject());
            }
            finally
            {
                h.Free();
            }
        }

        private static void FlipVerticalInPlace(byte[] rgba, int width, int height)
        {
            int row = width * 4;
            var tmp = new byte[row];
            int h2 = height / 2;
            for (int y = 0; y < h2; y++)
            {
                int yTop = y * row;
                int yBot = (height - 1 - y) * row;
                Buffer.BlockCopy(rgba, yTop, tmp, 0, row);
                Buffer.BlockCopy(rgba, yBot, rgba, yTop, row);
                Buffer.BlockCopy(tmp, 0, rgba, yBot, row);
            }
        }
    }
}
