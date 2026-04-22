using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class Palette
    {
        public const float SandBgR = 0.914f, SandBgG = 0.875f, SandBgB = 0.784f;
        public const float LightOchreR = 0.839f, LightOchreG = 0.745f, LightOchreB = 0.541f;
        public const float BaseOchreR = 0.745f, BaseOchreG = 0.584f, BaseOchreB = 0.353f;
        public const float DarkOchreR = 0.604f, DarkOchreG = 0.416f, DarkOchreB = 0.239f;
        public const float DeepBrownR = 0.427f, DeepBrownG = 0.271f, DeepBrownB = 0.161f;
        public const float CrowAccentR = 0.722f, CrowAccentG = 0.361f, CrowAccentB = 0.196f;
        public const float BucketVioletR = 0.44f, BucketVioletG = 0.36f, BucketVioletB = 0.68f;
        public const float BucketVioletDeepR = 0.30f, BucketVioletDeepG = 0.24f, BucketVioletDeepB = 0.46f;
        public const float ShirtBlueR = 0.32f, ShirtBlueG = 0.58f, ShirtBlueB = 0.92f;
        public static void GlColorSandBg() => Gl.glColor3f(SandBgR, SandBgG, SandBgB);
        public static void GlColorLightOchre() => Gl.glColor3f(LightOchreR, LightOchreG, LightOchreB);
        public static void GlColorBaseOchre() => Gl.glColor3f(BaseOchreR, BaseOchreG, BaseOchreB);
        public static void GlColorDarkOchre() => Gl.glColor3f(DarkOchreR, DarkOchreG, DarkOchreB);
        public static void GlColorDeepBrown() => Gl.glColor3f(DeepBrownR, DeepBrownG, DeepBrownB);
        public static void GlColorCrowAccent() => Gl.glColor3f(CrowAccentR, CrowAccentG, CrowAccentB);
        public static void GlColorBucketViolet() => Gl.glColor3f(BucketVioletR, BucketVioletG, BucketVioletB);
        public static void GlColorBucketVioletDeep() => Gl.glColor3f(BucketVioletDeepR, BucketVioletDeepG, BucketVioletDeepB);
        public static void GlColorShirtBlue() => Gl.glColor3f(ShirtBlueR, ShirtBlueG, ShirtBlueB);
    }
}