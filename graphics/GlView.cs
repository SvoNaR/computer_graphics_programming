using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class GlView
    {
        public static void Apply(FlyCamera camera, int width, int height)
        {
            if (width <= 0)
                width = 1;
            if (height <= 0)
                height = 1;
            Gl.glViewport(0, 0, width, height);
            Gl.glMatrixMode(Gl.GL_PROJECTION);
            Gl.glLoadIdentity();
            camera.ApplyProjection(width, height);
            Gl.glMatrixMode(Gl.GL_MODELVIEW);
            Gl.glLoadIdentity();
            Gl.glMatrixMode(Gl.GL_TEXTURE);
            Gl.glLoadIdentity();
            Gl.glMatrixMode(Gl.GL_MODELVIEW);
        }
    }
}