namespace project_PRI122_Smirnov
{
    public interface IAppScene
    {
        void OnEnter();
        void OnExit();
        void Update(float deltaSeconds);
        void Render(FlyCamera camera, int viewportWidth, int viewportHeight);
        void ResetToDefault();
    }
}
