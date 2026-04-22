using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class Scene2DRaster : IAppScene
    {
        private readonly RasterLayer _layer = new RasterLayer();
        private readonly RasterBuffer _buffer = new RasterBuffer();
        private readonly SpriteAtlas _atlas = new SpriteAtlas();
        private readonly BoyWalk _boy = new BoyWalk();
        private float _swingPhase;
        private bool _blurEnabled;
        private int _blurRadius = 2;
        private bool _boyFaceLeft;

        public bool BlurEnabled => _blurEnabled;
        public int BlurRadius
        {
            get => _blurRadius;
            set => _blurRadius = Math.Max(1, Math.Min(8, value));
        }

        public bool CrowFlightAnimationEnabled { get; set; }

        public void SetBlurEnabled(bool enabled)
        {
            _blurEnabled = enabled;
        }

        public void ToggleBlur()
        {
            _blurEnabled = !_blurEnabled;
        }

        public void OnEnter()
        {
        }

        public void OnExit()
        {
            _buffer.ReleaseGl();
            Textures.RestoreSamplerState();
        }

        public void Update(float deltaSeconds)
        {
            _swingPhase += deltaSeconds;
            float px = _boy.X;
            _boy.Update(deltaSeconds);
            if (ArrowWalk.HorizontalArrowsDown)
            {
                if (_boy.X < px - 0.02f)
                    _boyFaceLeft = true;
                else if (_boy.X > px + 0.02f)
                    _boyFaceLeft = false;
            }
        }

        public void ResetToDefault()
        {
            _swingPhase = 0f;
            _boy.Reset();
            _boyFaceLeft = false;
        }

        public void Render(FlyCamera camera, int viewportWidth, int viewportHeight)
        {
            int vw = Math.Max(1, viewportWidth);
            int vh = Math.Max(1, viewportHeight);
            Textures.EnsureInitialized();
            _atlas.EnsureLoaded();
            if (_blurEnabled)
            {
                Layout2D.FitToViewport(RasterBuffer.BufferWidth, RasterBuffer.BufferHeight, out float scX, out float scY, out float ox, out float oy);
                _buffer.PresentToViewport(() => DrawSceneContent(scX, scY, ox, oy), vw, vh, true, _blurRadius);
            }
            else
            {
                Layout2D.FitToViewport(vw, vh, out float scX, out float scY, out float ox, out float oy);
                Gl.glViewport(0, 0, vw, vh);
                Gl.glMatrixMode(Gl.GL_PROJECTION);
                Gl.glLoadIdentity();
                Gl.glOrtho(0, vw, vh, 0, -1, 1);
                Gl.glMatrixMode(Gl.GL_MODELVIEW);
                Gl.glLoadIdentity();
                Gl.glDisable(Gl.GL_DEPTH_TEST);
                Gl.glDisable(Gl.GL_LIGHTING);
                Gl.glClearColor(
                    Palette.SandBgR * 0.62f + Palette.DeepBrownR * 0.38f,
                    Palette.SandBgG * 0.62f + Palette.DeepBrownG * 0.38f,
                    Palette.SandBgB * 0.62f + Palette.DeepBrownB * 0.38f,
                    1f);
                Gl.glClear(Gl.GL_COLOR_BUFFER_BIT | Gl.GL_DEPTH_BUFFER_BIT);
                DrawSceneContent(scX, scY, ox, oy);
            }

            Gl.glEnable(Gl.GL_DEPTH_TEST);
            Gl.glEnable(Gl.GL_LIGHTING);
        }

        private void DrawSceneContent(float scaleX, float scaleY, float offsetX, float offsetY)
        {
            _layer.Draw(scaleX, scaleY, offsetX, offsetY, _swingPhase);
            DrawCharacters(scaleX, scaleY, offsetX, offsetY);
        }

        private void DrawCharacters(float scaleX, float scaleY, float offsetX, float offsetY)
        {
            bool moving = ArrowWalk.AnyArrowDown;
            int boyTex;
            if (moving && _atlas.WalkCycleOk)
            {
                int step = ((int)(_boy.WalkPhase * 3f / (2f * (float)Math.PI))) % 3;
                boyTex = _atlas.BoyWalkFrame(step);
            }
            else
                boyTex = _atlas.BoyIdle;
            float boyHalfW = 5.2f;
            float boyHalfH = 10.5f;
            float boyFeetY = _boy.Y + Layout2D.BoySpriteBottomDy;
            if (_atlas.BoyOk)
                SpriteDraw.DrawBottomCenter(boyTex, _boy.X, boyFeetY, boyHalfW, boyHalfH, flipU: _boyFaceLeft, scaleX, scaleY, offsetX, offsetY);
        }
    }
}
