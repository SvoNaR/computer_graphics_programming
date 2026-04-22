using System.Windows.Forms;

namespace project_PRI122_Smirnov
{
    internal interface IFormShortcuts
    {
        bool ShortcutInputEnabled { get; }
        AppMode CurrentAppMode { get; }
        void ExitApplication();
        void ToggleFlyCamera3D();
        void SetOrthogonalProjection();
        void SetPerspectiveProjection();
        void GoToScene3D();
        void GoToScene2DVector();
        void GoToScene2DRaster();
        void ToggleRasterBlurAndSyncMenu();
        void OpenInstructions();
        void OpenAbout();
        void ToggleCrowAnimationAndSyncMenu();
        void ToggleFullScreenAndSyncMenu();
        void ToggleShadows3DAndSyncMenu();
        void ToggleSceneAnimations3DAndSyncMenu();
    }

    internal sealed class FormShortcuts
    {
        private readonly IFormShortcuts _host;
        private bool _escapeWasDown;
        private bool _hotkeyCWasDown;
        private bool _hotkeyOWasDown;
        private bool _hotkeyPWasDown;
        private bool _hotkeyDigit1WasDown;
        private bool _hotkeyDigit2WasDown;
        private bool _hotkeyDigit3WasDown;
        private bool _hotkeyBWasDown;
        private bool _hotkeyF1WasDown;
        private bool _hotkeyF2WasDown;
        private bool _hotkeyVWasDown;
        private bool _hotkeyTWasDown;
        private bool _hotkeyNWasDown;

        public FormShortcuts(IFormShortcuts host)
        {
            _host = host;
        }

        public void ProcessFrame()
        {
            bool esc = KeyState.IsKeyDown(Keys.Escape);
            if (esc && !_escapeWasDown)
                _host.ExitApplication();
            _escapeWasDown = esc;

            if (!_host.ShortcutInputEnabled)
                return;

            KeyEdge.OnPress(Keys.C, ref _hotkeyCWasDown, () =>
            {
                if (_host.CurrentAppMode != AppMode.Scene3D)
                    return;
                _host.ToggleFlyCamera3D();
            });
            KeyEdge.OnPress(Keys.O, ref _hotkeyOWasDown, () =>
            {
                if (_host.CurrentAppMode != AppMode.Scene3D)
                    return;
                _host.SetOrthogonalProjection();
            });
            KeyEdge.OnPress(Keys.P, ref _hotkeyPWasDown, () =>
            {
                if (_host.CurrentAppMode != AppMode.Scene3D)
                    return;
                _host.SetPerspectiveProjection();
            });

            bool down1 = KeyState.IsKeyDown(Keys.D1) || KeyState.IsKeyDown(Keys.NumPad1);
            if (down1 && !_hotkeyDigit1WasDown)
                _host.GoToScene3D();
            _hotkeyDigit1WasDown = down1;

            bool down2 = KeyState.IsKeyDown(Keys.D2) || KeyState.IsKeyDown(Keys.NumPad2);
            if (down2 && !_hotkeyDigit2WasDown)
                _host.GoToScene2DVector();
            _hotkeyDigit2WasDown = down2;

            bool down3 = KeyState.IsKeyDown(Keys.D3) || KeyState.IsKeyDown(Keys.NumPad3);
            if (down3 && !_hotkeyDigit3WasDown)
                _host.GoToScene2DRaster();
            _hotkeyDigit3WasDown = down3;

            KeyEdge.OnPress(Keys.B, ref _hotkeyBWasDown, () =>
            {
                if (_host.CurrentAppMode != AppMode.Scene2DRaster)
                    return;
                _host.ToggleRasterBlurAndSyncMenu();
            });
            KeyEdge.OnPress(Keys.F1, ref _hotkeyF1WasDown, _host.OpenInstructions);
            KeyEdge.OnPress(Keys.F2, ref _hotkeyF2WasDown, _host.OpenAbout);
            KeyEdge.OnPress(Keys.V, ref _hotkeyVWasDown, _host.ToggleCrowAnimationAndSyncMenu);
            KeyEdge.OnPress(Keys.T, ref _hotkeyTWasDown, () =>
            {
                if (_host.CurrentAppMode != AppMode.Scene3D)
                    return;
                _host.ToggleShadows3DAndSyncMenu();
            });
            KeyEdge.OnPress(Keys.N, ref _hotkeyNWasDown, () =>
            {
                if (_host.CurrentAppMode != AppMode.Scene3D)
                    return;
                _host.ToggleSceneAnimations3DAndSyncMenu();
            });
        }

        public bool TryHandleFullScreenToggle(Keys keyData)
        {
            if (keyData != Keys.F11)
                return false;
            _host.ToggleFullScreenAndSyncMenu();
            return true;
        }
    }
}
