using System.Collections.Generic;

namespace project_PRI122_Smirnov
{
    public sealed class Scenes
    {
        private readonly Dictionary<AppMode, IAppScene> _scenes = new Dictionary<AppMode, IAppScene>();
        public AppMode CurrentMode { get; private set; } = AppMode.Scene3D;

        public void Register(AppMode mode, IAppScene scene) => _scenes[mode] = scene;

        public void EnterCurrent()
        {
            _scenes[CurrentMode].OnEnter();
        }

        public bool TrySetMode(AppMode next)
        {
            if (next == CurrentMode || !_scenes.ContainsKey(next))
                return false;
            _scenes[CurrentMode].OnExit();
            CurrentMode = next;
            _scenes[CurrentMode].OnEnter();
            return true;
        }

        public void Update(float deltaSeconds)
        {
            _scenes[CurrentMode].Update(deltaSeconds);
        }

        public void Render(FlyCamera camera, int viewportWidth, int viewportHeight)
        {
            _scenes[CurrentMode].Render(camera, viewportWidth, viewportHeight);
        }
    }
}
