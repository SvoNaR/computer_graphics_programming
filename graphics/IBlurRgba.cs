namespace project_PRI122_Smirnov
{
    public interface IBlurRgba
    {
        void Apply(byte[] rgba, int width, int height, int radius);
    }
}
