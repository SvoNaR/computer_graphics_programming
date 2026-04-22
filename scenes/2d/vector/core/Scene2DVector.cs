using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class Scene2DVector : IAppScene
    {
        private readonly VectorBackdrop _backdrop = new VectorBackdrop();
        private readonly DragonFractal _dragonFractal = new DragonFractal();
        private readonly BallRevolution _ball = new BallRevolution();
        private readonly BoyWalk _boy = new BoyWalk();
        private readonly BoyDraw _boyDraw = new BoyDraw();
        private readonly CrowFlight _crow = new CrowFlight();
        private readonly CrowDraw _crowDraw = new CrowDraw();
        private float _swingPhase;

        public bool CrowFlightAnimationEnabled
        {
            get => _crow.FlightEnabled;
            set => _crow.FlightEnabled = value;
        }

        public void OnEnter()
        {
        }

        public void OnExit()
        {
        }

        public void Update(float deltaSeconds)
        {
            _swingPhase += deltaSeconds;
            _boy.Update(deltaSeconds);
            _crow.Update(deltaSeconds, _boy.X, _boy.Y);
            _ball.Update(deltaSeconds);
        }

        public void ResetToDefault()
        {
            _swingPhase = 0f;
            _boy.Reset();
            _crow.Reset();
            _ball.Reset();
        }

        public void Render(FlyCamera camera, int viewportWidth, int viewportHeight)
        {
            Layout2D.FitToViewport(viewportWidth, viewportHeight, out float scX, out float scY, out float ox, out float oy);
            Gl.glMatrixMode(Gl.GL_PROJECTION);
            Gl.glLoadIdentity();
            Gl.glOrtho(0, viewportWidth, viewportHeight, 0, -1, 1);
            Gl.glMatrixMode(Gl.GL_MODELVIEW);
            Gl.glLoadIdentity();
            Gl.glClearColor(
                Palette.SandBgR * 0.62f + Palette.DeepBrownR * 0.38f,
                Palette.SandBgG * 0.62f + Palette.DeepBrownG * 0.38f,
                Palette.SandBgB * 0.62f + Palette.DeepBrownB * 0.38f,
                1f);
            Gl.glClear(Gl.GL_COLOR_BUFFER_BIT | Gl.GL_DEPTH_BUFFER_BIT);
            Gl.glDisable(Gl.GL_LIGHTING);
            Gl.glDisable(Gl.GL_DEPTH_TEST);
            _backdrop.Draw(scX, scY, ox, oy, _swingPhase);
            _dragonFractal.Draw(scX, scY, ox, oy);
            _ball.Draw(scX, scY, ox, oy);
            _boyDraw.Draw(_boy.X, _boy.Y, scX, scY, ox, oy, _boy.WalkPhase);
            _crowDraw.Draw(_crow.X, _crow.Y, scX, scY, ox, oy, _crow.WingPhase);
            Gl.glEnable(Gl.GL_DEPTH_TEST);
            Gl.glEnable(Gl.GL_LIGHTING);
        }
    }
}
