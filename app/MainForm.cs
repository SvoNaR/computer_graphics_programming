using System;
using System.Drawing;
using System.Windows.Forms;
using Tao.FreeGlut;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public partial class MainForm : Form, IFormShortcuts
    {
        private readonly FlyCamera _camera = new FlyCamera();
        private readonly Scenes _scenes = new Scenes();
        private readonly StepTimer _stepTimer = new StepTimer();
        private readonly FlyMove _flyMove = new FlyMove();
        private readonly FormShortcuts _shortcuts;
        private readonly DragLook _dragLook = new DragLook();
        private readonly Scene3D _scene3D = new Scene3D();
        private readonly Scene2DVector _scene2DVector = new Scene2DVector();
        private readonly Scene2DRaster _scene2DRaster = new Scene2DRaster();
        private const float CameraMoveSpeed = 17f;
        private bool _freeFlightEnabled = true;
        private bool _fullScreen;
        private FormBorderStyle _savedBorderStyle;
        private Rectangle _savedBounds;
        private bool _savedMaximized;
        private int _rmbObjectLastX;
        private bool _rmbObjectDragging;
        public MainForm()
        {
            InitializeComponent();
            _shortcuts = new FormShortcuts(this);
            AnT.InitializeContexts();
            SetupGlBasics();
            ApplyInitialViewport();
            _scenes.Register(AppMode.Scene3D, _scene3D);
            _scenes.Register(AppMode.Scene2DVector, _scene2DVector);
            _scenes.Register(AppMode.Scene2DRaster, _scene2DRaster);
            _scene3D.BindCameraBounds(_camera);
            _scene3D.ApplyDefaultCamera(_camera);
            _scenes.EnterCurrent();
            ApplyCrowFlightAnimationToAllScenes(полётВороныToolStripMenuItem.Checked);
            размытиеРастраToolStripMenuItem.Checked = _scene2DRaster.BlurEnabled;
            renderTimer.Start();
        }

        private void RunOnWorld3D(Action<World3D> action)
        {
            if (_scenes.CurrentMode != AppMode.Scene3D)
                return;
            action(_scene3D.World);
            DrawFrame();
        }

        private void обМальчикПоворотВлевоToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustBoyGeomYaw(-45f));

        private void обМальчикПоворотВправоToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustBoyGeomYaw(45f));

        private void обМальчикМасштабМинусToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustBoyGeomScale(-0.08f));

        private void обМальчикМасштабПлюсToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustBoyGeomScale(0.08f));

        private void обМальчикКомбоToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.ApplyBoyCombinedTransform());

        private void обВоронаПоворотВлевоToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustCrowGeomYaw(-45f));

        private void обВоронаПоворотВправоToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustCrowGeomYaw(45f));

        private void обВоронаМасштабМинусToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustCrowGeomScale(-0.08f));

        private void обВоронаМасштабПлюсToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustCrowGeomScale(0.08f));

        private void обВоронаКомбоToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.ApplyCrowCombinedTransform());

        private void обСбросТрансформацийToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.ResetObjectTransforms());

        private void обСветЯрчеToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustLightLevel(0.1f));

        private void обСветТемнееToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.AdjustLightLevel(-0.1f));

        private void обСбросСветаToolStripMenuItem_Click(object sender, EventArgs e) =>
            RunOnWorld3D(w => w.ResetLightToDefault());

        private void обРазмытиеТекстур3DToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (AnT.IsHandleCreated)
                AnT.MakeCurrent();
            Textures.SetCpuBlurAllTexturesEnabled(обРазмытиеТекстур3DToolStripMenuItem.Checked);
            DrawFrame();
        }

        private void SetupGlBasics()
        {
            try
            {
                Glut.glutInit();
                Glut.glutInitDisplayMode(Glut.GLUT_RGB | Glut.GLUT_DOUBLE | Glut.GLUT_DEPTH);
            }
            catch
            {
            }

            GlBase.LightingDefaults();
            GlSun.DefaultMaterial();
            Gl.glClearColor(Palette.SandBgR, Palette.SandBgG, Palette.SandBgB, 1f);
        }

        private void ApplyInitialViewport()
        {
            if (!AnT.IsHandleCreated)
                return;
            AnT.MakeCurrent();
            int w = Math.Max(1, AnT.Width);
            int h = Math.Max(1, AnT.Height);
            GlView.Apply(_camera, w, h);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            обРазмытиеТекстур3DToolStripMenuItem.Checked = Textures.CpuBlurAllTexturesEnabled;
            ApplyInitialViewport();
            DrawFrame();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            BeginInvoke((MethodInvoker)delegate
            {
                ApplyInitialViewport();
                DrawFrame();
            });
        }

        private void renderTimer_Tick(object sender, EventArgs e)
        {
            _shortcuts.ProcessFrame();
            float dt = _stepTimer.Tick();
            if (_freeFlightEnabled && _scenes.CurrentMode == AppMode.Scene3D)
                _flyMove.Apply(_camera, dt, CameraMoveSpeed);
            _scenes.Update(dt);
            UpdateStatusBar(dt);
            DrawFrame();
        }

        private void UpdateStatusBar(float dt)
        {
            float fps = dt > 1e-4f ? 1f / dt : 0f;
            statusStripLabel.Text = $"FPS: {fps:F0}";
        }

        private void DrawFrame()
        {
            if (!AnT.IsHandleCreated)
                return;
            AnT.MakeCurrent();
            int w = Math.Max(1, AnT.Width);
            int h = Math.Max(1, AnT.Height);
            Gl.glClear(Gl.GL_COLOR_BUFFER_BIT | Gl.GL_DEPTH_BUFFER_BIT);
            GlView.Apply(_camera, w, h);
            _scenes.Render(_camera, w, h);
            AnT.SwapBuffers();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            ApplyInitialViewport();
            DrawFrame();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e) => Close();
        private void полноэкранныйРежимToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleFullScreen();
            полноэкранныйРежимToolStripMenuItem.Checked = _fullScreen;
        }

        private void ToggleFullScreen()
        {
            if (!_fullScreen)
            {
                _savedBorderStyle = FormBorderStyle;
                _savedMaximized = WindowState == FormWindowState.Maximized;
                _savedBounds = _savedMaximized ? RestoreBounds : Bounds;
                главноеМенюMenuStrip.Visible = false;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                _fullScreen = true;
            }
            else
            {
                главноеМенюMenuStrip.Visible = true;
                FormBorderStyle = _savedBorderStyle;
                WindowState = FormWindowState.Normal;
                Bounds = _savedBounds;
                if (_savedMaximized)
                    WindowState = FormWindowState.Maximized;
                _fullScreen = false;
            }
        }

        private void ортогональнаяПроекцияToolStripMenuItem_Click(object sender, EventArgs e) => SetOrthogonalProjection();
        private void перспективнаяПроекцияToolStripMenuItem_Click(object sender, EventArgs e) => SetPerspectiveProjection();
        private void SetOrthogonalProjection()
        {
            _camera.UsePerspective = false;
            ортогональнаяПроекцияToolStripMenuItem.Checked = true;
            перспективнаяПроекцияToolStripMenuItem.Checked = false;
            ApplyInitialViewport();
            DrawFrame();
        }

        private void SetPerspectiveProjection()
        {
            _camera.UsePerspective = true;
            перспективнаяПроекцияToolStripMenuItem.Checked = true;
            ортогональнаяПроекцияToolStripMenuItem.Checked = false;
            ApplyInitialViewport();
            DrawFrame();
        }

        private void свободныйПолётToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _freeFlightEnabled = свободныйПолётToolStripMenuItem.Checked;
            if (!_freeFlightEnabled)
                _dragLook.EndDrag();
        }

        private void _3DПлощадка1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_scenes.TrySetMode(AppMode.Scene3D))
                return;
            SetSceneMenuChecks(_3DПлощадка1ToolStripMenuItem);
            _scene3D.ApplyDefaultCamera(_camera);
            ApplyInitialViewport();
            DrawFrame();
        }

        private void криваяДракона2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_scenes.TrySetMode(AppMode.Scene2DVector))
                return;
            SetSceneMenuChecks(криваяДракона2ToolStripMenuItem);
            ApplyCrowFlightAnimationToAllScenes(полётВороныToolStripMenuItem.Checked);
            DrawFrame();
        }

        private void растрИРазмытие3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_scenes.TrySetMode(AppMode.Scene2DRaster))
                return;
            SetSceneMenuChecks(растрИРазмытие3ToolStripMenuItem);
            ApplyCrowFlightAnimationToAllScenes(полётВороныToolStripMenuItem.Checked);
            размытиеРастраToolStripMenuItem.Checked = _scene2DRaster.BlurEnabled;
            SyncBlurRadiusMenuFromScene();
            DrawFrame();
        }

        private void размытиеРастраToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scene2DRaster.SetBlurEnabled(размытиеРастраToolStripMenuItem.Checked);
            DrawFrame();
        }

        private void размытиеРадиус1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyRasterBlurRadius(1);
        }

        private void размытиеРадиус2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyRasterBlurRadius(2);
        }

        private void размытиеРадиус4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyRasterBlurRadius(4);
        }

        private void ApplyRasterBlurRadius(int radius)
        {
            _scene2DRaster.BlurRadius = radius;
            SetBlurRadiusMenuChecksForRadius(radius);
            DrawFrame();
        }

        private void SyncBlurRadiusMenuFromScene()
        {
            SetBlurRadiusMenuChecksForRadius(_scene2DRaster.BlurRadius);
        }

        private void SetBlurRadiusMenuChecksForRadius(int radius)
        {
            размытиеРадиус1ToolStripMenuItem.Checked = radius == 1;
            размытиеРадиус2ToolStripMenuItem.Checked = radius >= 2 && radius < 4;
            размытиеРадиус4ToolStripMenuItem.Checked = radius >= 4;
        }

        private void полётВороныToolStripMenuItem_Click(object sender, EventArgs e) =>
            ApplyCrowFlightAnimationToAllScenes(полётВороныToolStripMenuItem.Checked);

        private void ApplyCrowFlightAnimationToAllScenes(bool enabled)
        {
            _scene3D.CrowFlightAnimationEnabled = enabled;
            _scene2DVector.CrowFlightAnimationEnabled = enabled;
            _scene2DRaster.CrowFlightAnimationEnabled = enabled;
        }

        private void тени3DToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scene3D.ShadowsEnabled = тени3DToolStripMenuItem.Checked;
        }

        private void анимации3DToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scene3D.SceneAnimationsEnabled = анимации3DToolStripMenuItem.Checked;
        }

        private void SetSceneMenuChecks(ToolStripMenuItem checkedSceneItem)
        {
            _3DПлощадка1ToolStripMenuItem.Checked = ReferenceEquals(checkedSceneItem, _3DПлощадка1ToolStripMenuItem);
            криваяДракона2ToolStripMenuItem.Checked = ReferenceEquals(checkedSceneItem, криваяДракона2ToolStripMenuItem);
            растрИРазмытие3ToolStripMenuItem.Checked = ReferenceEquals(checkedSceneItem, растрИРазмытие3ToolStripMenuItem);
        }

        private void управлениеToolStripMenuItem_Click(object sender, EventArgs e) => AppDialogs.ShowInstructionMessageBox(this);

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e) => AppDialogs.ShowAboutMessageBox(this);

        private void AnT_MouseDown(object sender, MouseEventArgs e)
        {
            if (_scenes.CurrentMode != AppMode.Scene3D)
                return;
            if (e.Button == MouseButtons.Right && (ModifierKeys == Keys.Shift || ModifierKeys == Keys.Control))
            {
                _rmbObjectDragging = true;
                _rmbObjectLastX = e.X;
                return;
            }

            if (!_freeFlightEnabled)
                return;
            if (e.Button == MouseButtons.Left)
                _dragLook.BeginDrag(e.X, e.Y);
        }

        private void AnT_MouseMove(object sender, MouseEventArgs e)
        {
            if (_scenes.CurrentMode == AppMode.Scene3D && _rmbObjectDragging)
            {
                int dx = e.X - _rmbObjectLastX;
                _rmbObjectLastX = e.X;
                if (dx != 0)
                {
                    if (ModifierKeys == Keys.Shift)
                        _scene3D.World.ApplyObjectYawFromMouseDragBoy(dx);
                    else if (ModifierKeys == Keys.Control)
                        _scene3D.World.ApplyObjectYawFromMouseDragCrow(dx);
                }

                DrawFrame();
                return;
            }

            if (!_freeFlightEnabled || _scenes.CurrentMode != AppMode.Scene3D)
                return;
            _dragLook.MoveTo(e.X, e.Y, _camera);
        }

        private void AnT_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                _rmbObjectDragging = false;
            if (e.Button == MouseButtons.Left)
                _dragLook.EndDrag();
        }

        private void AnT_MouseWheel(object sender, MouseEventArgs e)
        {
            if (!_freeFlightEnabled || _scenes.CurrentMode != AppMode.Scene3D)
                return;
            float step = e.Delta > 0 ? 1.6f : -1.6f;
            _camera.ZoomAlongView(step);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_shortcuts.TryHandleFullScreenToggle(keyData))
                return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        bool IFormShortcuts.ShortcutInputEnabled => ContainsFocus;

        AppMode IFormShortcuts.CurrentAppMode => _scenes.CurrentMode;

        void IFormShortcuts.ExitApplication() => Close();

        void IFormShortcuts.ToggleFlyCamera3D()
        {
            _freeFlightEnabled = !_freeFlightEnabled;
            свободныйПолётToolStripMenuItem.Checked = _freeFlightEnabled;
            if (!_freeFlightEnabled)
                _dragLook.EndDrag();
        }

        void IFormShortcuts.SetOrthogonalProjection() => SetOrthogonalProjection();

        void IFormShortcuts.SetPerspectiveProjection() => SetPerspectiveProjection();

        void IFormShortcuts.GoToScene3D() =>
            _3DПлощадка1ToolStripMenuItem_Click(_3DПлощадка1ToolStripMenuItem, EventArgs.Empty);

        void IFormShortcuts.GoToScene2DVector() =>
            криваяДракона2ToolStripMenuItem_Click(криваяДракона2ToolStripMenuItem, EventArgs.Empty);

        void IFormShortcuts.GoToScene2DRaster() =>
            растрИРазмытие3ToolStripMenuItem_Click(растрИРазмытие3ToolStripMenuItem, EventArgs.Empty);

        void IFormShortcuts.ToggleRasterBlurAndSyncMenu()
        {
            if (_scenes.CurrentMode != AppMode.Scene2DRaster)
                return;
            _scene2DRaster.ToggleBlur();
            размытиеРастраToolStripMenuItem.Checked = _scene2DRaster.BlurEnabled;
        }

        void IFormShortcuts.OpenInstructions() =>
            управлениеToolStripMenuItem_Click(управлениеToolStripMenuItem, EventArgs.Empty);

        void IFormShortcuts.OpenAbout() =>
            оПрограммеToolStripMenuItem_Click(оПрограммеToolStripMenuItem, EventArgs.Empty);

        void IFormShortcuts.ToggleCrowAnimationAndSyncMenu()
        {
            полётВороныToolStripMenuItem.Checked = !полётВороныToolStripMenuItem.Checked;
            ApplyCrowFlightAnimationToAllScenes(полётВороныToolStripMenuItem.Checked);
        }

        void IFormShortcuts.ToggleFullScreenAndSyncMenu()
        {
            ToggleFullScreen();
            полноэкранныйРежимToolStripMenuItem.Checked = _fullScreen;
        }

        void IFormShortcuts.ToggleShadows3DAndSyncMenu()
        {
            if (_scenes.CurrentMode != AppMode.Scene3D)
                return;
            тени3DToolStripMenuItem.Checked = !тени3DToolStripMenuItem.Checked;
            _scene3D.ShadowsEnabled = тени3DToolStripMenuItem.Checked;
        }

        void IFormShortcuts.ToggleSceneAnimations3DAndSyncMenu()
        {
            if (_scenes.CurrentMode != AppMode.Scene3D)
                return;
            анимации3DToolStripMenuItem.Checked = !анимации3DToolStripMenuItem.Checked;
            _scene3D.SceneAnimationsEnabled = анимации3DToolStripMenuItem.Checked;
        }
    }
}