namespace project_PRI122_Smirnov
{
    public static class Camera3D
    {
        public static void ApplySceneBounds(FlyCamera camera)
        {
            float h = Layout3D.GroundHalf + 8f;
            camera.SceneMinX = -h;
            camera.SceneMaxX = h;
            camera.SceneMinZ = -h;
            camera.SceneMaxZ = h;
            camera.SceneMinY = 0.85f;
            camera.SceneMaxY = 42f;
        }

        public static void ApplyDefaultFraming(FlyCamera camera) =>
            camera.ApplyScene3DFraming();
    }
}
