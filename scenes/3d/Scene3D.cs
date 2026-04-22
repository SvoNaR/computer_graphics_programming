using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class Scene3D : IAppScene
    {
        private readonly World3D _world = new World3D();
        private float _ambientBobPhase;
        public World3D World => _world;
        public Scene3D()
        {
            _world.Reset();
        }

        public void OnEnter()
        {
        }

        public void BindCameraBounds(FlyCamera camera) =>
            Camera3D.ApplySceneBounds(camera);

        public void ApplyDefaultCamera(FlyCamera camera) =>
            Camera3D.ApplyDefaultFraming(camera);

        public bool CrowFlightAnimationEnabled
        {
            get => _world.CrowFlightAnimationEnabled;
            set => _world.CrowFlightAnimationEnabled = value;
        }

        public bool ShadowsEnabled { get; set; } = true;

        public bool SceneAnimationsEnabled
        {
            get => _world.SceneAnimationsEnabled;
            set => _world.SceneAnimationsEnabled = value;
        }
        public void OnExit()
        {
        }

        public void Update(float deltaSeconds)
        {
            _world.Update(deltaSeconds);
            if (SceneAnimationsEnabled)
                _ambientBobPhase += deltaSeconds * 3.1f;
        }

        public void ResetToDefault()
        {
            _world.Reset();
            _ambientBobPhase = 0f;
        }

        public void Render(FlyCamera camera, int viewportWidth, int viewportHeight)
        {
            Textures.EnsureInitialized();
            float rec = _world.Reconciliation01;
            float skyR = Palette.SandBgR + rec * 0.04f;
            float skyG = Palette.SandBgG + rec * 0.03f;
            float skyB = Palette.SandBgB + rec * 0.05f;
            Gl.glClearColor(skyR, skyG, skyB, 1f);
            GlBase.LightingDefaults();
            GlSun.Apply(_world.SunX, _world.SunY, _world.SunZ, rec, _world.LightLevel);
            GlSun.DefaultMaterial();
            Gl.glLoadIdentity();
            camera.LoadViewMatrix();
            float half = Layout3D.GroundHalf;
            float sx = _world.SunX, sy = _world.SunY, sz = _world.SunZ;
            float ms = Layout3D.MeshScale;
            float umbrellaPhase = _world.StoryPhase01 * 40f;
            GroundObject.Draw(half);
            PlayhouseObject.Draw();
            SandboxObject.Draw(umbrellaPhase);
            SwingSetObject.Draw(_world.SwingAngle, Layout3D.SwingX, Layout3D.SwingZ);
            ClimbFrameObject.Draw();
            FenceObject.Draw();
            HedgeObject.Draw();
            BenchObject.Draw();
            TreeObject.Draw();
            if (ShadowsEnabled)
            {
                DiskShadow.DrawDiskLayered(Layout3D.HouseX, Layout3D.HouseZ, 2.65f * ms, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(Layout3D.SwingX, Layout3D.SwingZ, 2.2f * ms, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(SandboxObject.CenterX, SandboxObject.CenterZ, SandboxObject.OuterRadius + 0.35f * ms, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(Layout3D.ClimbX, Layout3D.ClimbZ, ClimbFrameObject.GroupHalfExtentX + 0.35f * ms, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(Layout3D.SlideFootX, Layout3D.SlideFootZ, 1.6f * ms, sx, sy, sz, half);
                float swingPost = 2.05f * ms;
                DiskShadow.DrawDiskLayered(Layout3D.SwingX - swingPost, Layout3D.SwingZ, 0.5f * ms, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(Layout3D.SwingX + swingPost, Layout3D.SwingZ, 0.5f * ms, sx, sy, sz, half);
                SwingSetObject.GetSeatWorld(Layout3D.SwingX, Layout3D.SwingZ, _world.SwingAngle, out float seatX, out float seatY, out float seatZ);
                float seatRefY = GroundObject.SampleTerrainHeight(seatX, seatZ, half);
                DiskShadow.DrawDiskLayeredProjected(seatX, seatY, seatZ, seatRefY, 0.55f * ms, sx, sy, sz, half);
                SandboxObject.GetUmbrellaShadowGeometry(umbrellaPhase, out _, out float poleMidY, out float canopyY, out float canopyR);
                float sbx = SandboxObject.CenterX, sbz = SandboxObject.CenterZ;
                float sandRefY = GroundObject.SampleTerrainHeight(sbx, sbz, half);
                DiskShadow.DrawDiskProjected(sbx, poleMidY, sbz, sandRefY, 0.26f * ms, sx, sy, sz, 0.28f, 20, half);
                DiskShadow.DrawDiskProjected(sbx, canopyY, sbz, sandRefY, canopyR * 1.12f, sx, sy, sz, 0.34f, 28, half);
                DiskShadow.DrawDiskLayered(Layout3D.FormerTreeX, Layout3D.FormerTreeZ, 1.55f * ms, sx, sy, sz, half);
                FenceObject.ForEachStump((fx, fz) => DiskShadow.DrawDisk(fx, fz, 0.28f * ms, sx, sy, sz, 0.24f, 16, half));
                HedgeObject.ForEachCluster((hx, hz) => DiskShadow.DrawDisk(hx, hz, 0.52f * ms, sx, sy, sz, alpha: 0.36f, segments: 10, half));
                float benchR = 0.58f * ms;
                DiskShadow.DrawDiskLayered(Layout3D.Bench1X, Layout3D.Bench1Z, benchR, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(Layout3D.Bench2X, Layout3D.Bench2Z, benchR, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(Layout3D.Bench3X, Layout3D.Bench3Z, benchR, sx, sy, sz, half);
                float tuftGroundY = 0.04f * ms;
                for (int ti = 0; ti < GrassTuftsObject.TuftCount; ti++)
                {
                    GrassTuftsObject.GetTuftBase(ti, out float tgx, out float tgz);
                    float tuftRef = GroundObject.SampleTerrainHeight(tgx, tgz, half);
                    DiskShadow.DrawDiskProjected(tgx, tuftGroundY, tgz, tuftRef, 0.15f * ms, sx, sy, sz, 0.22f, 14, half);
                }

                DiskShadow.DrawDiskLayered(_world.BallX, _world.BallZ, 0.52f * ms, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(_world.BoyX, _world.BoyZ, 0.7f * ms, sx, sy, sz, half);
                float crowShadowR = (0.52f + Math.Min(1.1f, _world.CrowY * 0.07f)) * ms;
                DiskShadow.DrawDiskLayered(_world.CrowX, _world.CrowZ, crowShadowR, sx, sy, sz, half);
                DiskShadow.DrawDiskLayered(_world.BucketX, _world.BucketZ, 0.32f * ms, sx, sy, sz, half, contactUnderFoot: true);
            }
            SandboxToolsObject.Draw(_world.BucketX, _world.BucketY, _world.BucketZ, _world.BucketTiltDeg);
            BallObject.Draw(_world.BallX, _world.BallZ, World3D.BallRadius, _world.BallSquashVisual, _world.BallRenderBulge);
            NestObject.Draw(Layout3D.NestWorldX, Layout3D.NestWorldY, Layout3D.NestWorldZ, _ambientBobPhase);
            CrowObject.Draw(_world.CrowX, _world.CrowY, _world.CrowZ, _world.CrowHeadingYaw, _world.WingFlapAngle, _world.CrowSquashX, _world.CrowSquashY, _world.CrowSquashZ, _world.CrowGeomYawDeg, _world.CrowGeomScale);
            BoyObject.Draw(_world.BoyX, _world.BoyZ, _world.BoyFacingYaw, _ambientBobPhase, _world.BoyWalkPhase, _world.BoyYOffset, _world.BoySpeedXZ, _world.BoyGeomYawDeg, _world.BoyGeomScale);
            GrassTuftsObject.Draw(_ambientBobPhase);
            _world.Particles.Draw();
            SunObject.DrawHorizonMarker(_world.SunX, _world.SunY, _world.SunZ);
        }
    }
}