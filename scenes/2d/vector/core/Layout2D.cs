namespace project_PRI122_Smirnov
{
    public static class Layout2D
    {
        public const float SceneWidth = 200f;
        public const float SceneHeight = 118f;
        public const float GroundLineY = 70f;
        public const float BoyAnchorHalfW = 4.5f;
        public const float BoySpriteTopDy = 1.65f;
        public const float BoySpriteBottomDy = 20.5f;
        public const float WalkY = 86f;
        public static float WalkYMin => GroundLineY - BoySpriteTopDy + 0.4f;
        public static float WalkYMax => SceneHeight - BoySpriteBottomDy - 1.5f;
        public static float WalkXMin => BoyAnchorHalfW + 1.5f;
        public static float WalkXMax => SceneWidth - BoyAnchorHalfW - 1.5f;
        public const float SandboxOuterLeft = 64f;
        public const float SandboxOuterTop = 72f;
        public const float SandboxOuterW = 64f;
        public const float SandboxOuterH = 40f;
        public const float SandboxInnerPad = 3.2f;
        public const float SunCx = 168f;
        public const float SunCy = 20f;
        public const float SunR = 11f;
        public const float BallCx = 178f;
        public const float BallCy = WalkY - 2f;
        public const float BallScale = 5.2f;
        public const float HouseLeft = 10f;
        public const float HouseTop = 36f;
        public const float HouseW = 38f;
        public const float HouseH = 34f;
        public const float TreeTrunkLeft = 158f;
        public const float TreeTrunkTop = 52f;
        public const float TreeTrunkW = 10f;
        public const float TreeTrunkH = 38f;
        public const float TreeCrownCx = 166f;
        public const float TreeCrownCy = 48f;
        public const float CrowPerchX = 160f;
        public const float CrowPerchY = 46f;
        public const float BoyStartX = 32f;
        public const float BoyStartY = WalkY;

        public static void SandboxInnerRect(out float left, out float top, out float w, out float h)
        {
            left = SandboxOuterLeft + SandboxInnerPad;
            top = SandboxOuterTop + SandboxInnerPad;
            w = SandboxOuterW - 2f * SandboxInnerPad;
            h = SandboxOuterH - 2f * SandboxInnerPad;
        }

        public static bool IntersectsHouse(float x, float halfW)
        {
            return x + halfW > HouseLeft && x - halfW < HouseLeft + HouseW;
        }

        public static bool IntersectsSandbox(float x, float halfW)
        {
            return x + halfW > SandboxOuterLeft && x - halfW < SandboxOuterLeft + SandboxOuterW;
        }

        public static void FitToViewport(int viewportWidth, int viewportHeight, out float scaleX, out float scaleY, out float offsetX, out float offsetY)
        {
            scaleX = viewportWidth / SceneWidth;
            scaleY = viewportHeight / SceneHeight;
            offsetX = 0f;
            offsetY = 0f;
        }
    }
}
