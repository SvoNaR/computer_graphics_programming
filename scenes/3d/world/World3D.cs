using System;

namespace project_PRI122_Smirnov
{
    public sealed class World3D
    {
        public const float GroundHalf = Layout3D.GroundHalf;
        public const float BallRadius = 0.32f * Layout3D.MeshScale;
        public const float BucketRadius = 0.22f * Layout3D.MeshScale;
        private const float BallMass = 0.38f;
        private const float BucketMass = 1.35f;
        private const float BallBucketRestitution = 0.94f;
        private const float InnerBound = GroundHalf - 2.4f;

        private static readonly CubicSpline BallOrbitSplineX;
        private static readonly CubicSpline BallOrbitSplineY;
        private static readonly CubicSpline BallOrbitSplineZ;

        static World3D()
        {
            BallOrbitSplineX = new CubicSpline(new float[] { 1.18f, 0.42f, -1.05f, -0.78f, 0.22f, 1.18f });
            BallOrbitSplineY = new CubicSpline(new float[] { 0.34f, 0.82f, 0.58f, 0.74f, 0.38f, 0.34f });
            BallOrbitSplineZ = new CubicSpline(new float[] { 0.02f, 0.92f, 0.48f, -0.8f, -0.88f, 0.02f });
        }
        private const float DefaultSunX = -26f;
        private const float DefaultSunY = 44f;
        private const float DefaultSunZ = -16f;
        public float SunX = DefaultSunX;
        public float SunY = DefaultSunY;
        public float SunZ = DefaultSunZ;
        public float BoyGeomYawDeg { get; private set; }
        public float BoyGeomScale { get; private set; } = 1f;
        public float CrowGeomYawDeg { get; private set; }
        public float CrowGeomScale { get; private set; } = 1f;
        public float LightLevel { get; private set; } = 1f;
        public float BoyX;
        public float BoyZ;
        public float BoyYOffset;
        private float _boyVelX;
        private float _boyVelZ;
        private float _boyFacingYaw;
        public float CrowX;
        public float CrowY = 8f;
        public float CrowZ;
        public float CrowSquashX = 1f;
        public float CrowSquashY = 1f;
        public float CrowSquashZ = 1f;
        public float CrowHeadingYaw { get; private set; }

        private float _prevCrowX;
        private float _prevCrowZ;
        public float BallX;
        public float BallZ;
        public float BallVx;
        public float BallVz;
        public float BallSquash = 1f;
        public float BallSquashVisual => BallSquash * (1f - Math.Min(0.36f, _ballRubberSquash * 0.92f));
        public float BallRenderBulge { get; private set; } = 1f;

        public float BucketX;
        public float BucketZ;
        public float BucketVx;
        public float BucketVz;
        public float BucketY = 0.12f;
        public float BucketTiltDeg;
        private float _storyClock;
        private float _manualCrowTimer;
        private float _swingPhase;
        private float _squashTarget = 1f;
        private float _peckTimer;
        private bool _bucketStolenOnce;
        private float _boyWalkPhase;
        private float _sandboxDustPresence;
        private float _ballRubberSquash;
        private float _ballRubberVel;
        private float _crowVx;
        private float _crowVy;
        private float _crowVz;
        private float _ballOrbitPhase;
        private bool _wasCrowFlightEnabled;
        private bool _crowWasNearBoyForCaw;
        private float _crowCawRepeatTimer;
        private float _knockSoundCooldown;
        public bool CrowFlightAnimationEnabled { get; set; }
        public bool SceneAnimationsEnabled { get; set; } = true;
        public float SwingAngle { get; private set; }
        public float WingFlapAngle => (float)Math.Sin(_storyClock * 9.5f) * 0.55f;
        public float BoyFacingYaw => _boyFacingYaw;
        public float BoySpeedXZ => (float)Math.Sqrt(_boyVelX * _boyVelX + _boyVelZ * _boyVelZ);
        public float CrowOnSwing01 { get; private set; }
        public float StoryPhase01 => (_storyClock % 72f) / 72f;
        public float BoyWalkPhase => _boyWalkPhase;

        public float Reconciliation01
        {
            get
            {
                const float period = 72f;
                float u = (_storyClock % period) / period;
                if (u < 0.36f)
                    return 0f;
                return SmoothStep(0f, 1f, (u - 0.36f) / 0.48f);
            }
        }

        public Particles3D Particles { get; } = new Particles3D();

        public void Reset()
        {
            BoyX = -2.4f;
            BoyZ = 3.2f;
            BoyYOffset = 0f;
            _boyVelX = 0f;
            _boyVelZ = 0f;
            _boyFacingYaw = 0f;
            CrowX = Layout3D.NestWorldX;
            CrowY = Layout3D.NestWorldY + 0.22f;
            CrowZ = Layout3D.NestWorldZ;
            CrowSquashX = CrowSquashY = CrowSquashZ = 1f;
            CrowHeadingYaw = 0f;
            _prevCrowX = CrowX;
            _prevCrowZ = CrowZ;
            BallX = Layout3D.BallX;
            BallZ = Layout3D.BallZ;
            BallVx = BallVz = 0f;
            BallSquash = 1f;
            _ballRubberSquash = 0f;
            _ballRubberVel = 0f;
            BallRenderBulge = 1f;
            BucketX = Layout3D.BucketBaseX;
            BucketZ = Layout3D.BucketBaseZ;
            BucketVx = BucketVz = 0f;
            BucketY = 0.12f;
            BucketTiltDeg = 0f;
            _storyClock = 0f;
            _manualCrowTimer = 0f;
            _swingPhase = 0f;
            _squashTarget = 1f;
            _peckTimer = 0f;
            _bucketStolenOnce = false;
            _boyWalkPhase = 0f;
            _sandboxDustPresence = 0f;
            SwingAngle = 0f;
            CrowOnSwing01 = 0f;
            _crowVx = _crowVy = _crowVz = 0f;
            _ballOrbitPhase = 0f;
            _wasCrowFlightEnabled = CrowFlightAnimationEnabled;
            _crowWasNearBoyForCaw = false;
            _crowCawRepeatTimer = 0f;
            _knockSoundCooldown = 0f;
            SunX = DefaultSunX;
            SunY = DefaultSunY;
            SunZ = DefaultSunZ;
            BoyGeomYawDeg = 0f;
            BoyGeomScale = 1f;
            CrowGeomYawDeg = 0f;
            CrowGeomScale = 1f;
            LightLevel = 1f;
        }

        public void Update(float dt)
        {
            if (dt <= 0f || dt > 0.25f)
                dt = 0.016f;
            _knockSoundCooldown = Math.Max(0f, _knockSoundCooldown - dt);
            if (CrowFlightAnimationEnabled && !_wasCrowFlightEnabled)
                Sounds.PlayFlyCrow();
            bool anim = SceneAnimationsEnabled;
            if (anim)
                _storyClock += dt;
            float windPhase = _storyClock * 0.9f;
            PollCrowManual(dt);
            if (anim)
                UpdateSwing(dt);
            ApplyBoyKeyboard(dt);
            ApplyCrowMotion(dt, SwingAngle);
            IntegrateCrowPosition(dt);
            if (anim)
                StoryAmbient(dt);
            IntegrateBall(dt);
            IntegrateBucket(dt);
            ResolveBallBucketElastic();
            ResolveBallCrowImpulse();
            ResolveBoyObstacles();
            ResolveCrowObstacles(dt);
            ResolveBoyCrow(dt);
            if (anim)
                UpdateCrowBallInteraction(dt);
            if (anim)
                BallSquash += (_squashTarget - BallSquash) * Math.Min(1f, dt * 10f);
            if (anim)
                UpdateBallRubberDeform(dt);
            if (anim)
                SmoothCrowSquash(dt);
            if (anim)
                CrowOnSwing01 += (ComputeCrowOnSwingTarget() - CrowOnSwing01) * Math.Min(1f, dt * 2.6f);
            Clamp(ref BoyX, ref BoyZ, InnerBound - 0.45f);
            Clamp(ref CrowX, ref CrowZ, InnerBound);
            CrowY = Math.Max(0.32f, Math.Min(16f, CrowY));
            ClampBall();
            ClampBucket();
            float boySpeed = BoySpeedXZ;
            if (anim && boySpeed > 0.1f)
                _boyWalkPhase += dt * (1.05f + boySpeed * 2.25f);
            if (anim)
            {
                Particles.Update(dt, Layout3D.FormerTreeX, Layout3D.FormerTreeZ, windPhase);
                float dSand = Distance(BoyX, BoyZ, SandboxObject.CenterX, SandboxObject.CenterZ);
                float sandReach = SandboxObject.SandRadius + 0.42f;
                float sandTarget = dSand < sandReach ? 1f : 0f;
                _sandboxDustPresence += (sandTarget - _sandboxDustPresence) * Math.Min(1f, dt * 2.85f);
                if (_sandboxDustPresence > 0.02f)
                {
                    float yFeet = GroundObject.SampleTerrainHeight(BoyX, BoyZ, GroundHalf) + 0.035f;
                    float rate = _sandboxDustPresence * (2.8f + boySpeed * 24f);
                    Particles.EmitSandDust(BoyX, yFeet, BoyZ, rate, dt);
                }
            }

            float mdx = CrowX - _prevCrowX;
            float mdz = CrowZ - _prevCrowZ;
            if (Math.Abs(mdx) + Math.Abs(mdz) > 1e-4f)
                CrowHeadingYaw = (float)(Math.Atan2(mdx, mdz) + Math.PI);
            _prevCrowX = CrowX;
            _prevCrowZ = CrowZ;
            if (!CrowFlightAnimationEnabled)
                BoyYOffset *= 1f - Math.Min(1f, dt * 0.9f);
            if (anim)
                UpdateCrowProximityCaw(dt);
            _wasCrowFlightEnabled = CrowFlightAnimationEnabled;
        }

        private void StoryAmbient(float dt)
        {
            BucketTiltDeg *= 1f - Math.Min(1f, dt * 1.8f);
        }

        private void UpdateBallRubberDeform(float dt)
        {
            const float k = 68f;
            const float damp = 10f;
            _ballRubberVel += (-_ballRubberSquash * k - _ballRubberVel * damp) * dt;
            _ballRubberSquash += _ballRubberVel * dt;
            if (_ballRubberSquash < 0f)
            {
                _ballRubberSquash = 0f;
                if (_ballRubberVel < 0f)
                    _ballRubberVel *= 0.35f;
            }

            BallRenderBulge = 1f + Math.Min(0.38f, _ballRubberSquash) * 0.55f;
        }

        private void ImpulseBallRubber(float strength)
        {
            float s = Math.Min(1.15f, Math.Max(0f, strength));
            _ballRubberVel += s * 3.6f;
        }

        private void IntegrateBall(float dt)
        {
            float fr = (float)Math.Exp(-1.35 * dt);
            BallVx *= fr;
            BallVz *= fr;
            BallX += BallVx * dt;
            BallZ += BallVz * dt;
            ApplyHorizontalObstacles(ref BallX, ref BallZ, BallRadius, blockSandboxBorder: false);
            float dx = BallX - BoyX;
            float dz = BallZ - BoyZ;
            float d = (float)Math.Sqrt(dx * dx + dz * dz);
            const float pushR = 0.92f;
            if (d < pushR && d > 1e-4f)
            {
                float nbvx = _boyVelX;
                float nbvz = _boyVelZ;
                float bs = (float)Math.Sqrt(nbvx * nbvx + nbvz * nbvz);
                if (bs > 0.18f)
                {
                    nbvx /= bs;
                    nbvz /= bs;
                    float toward = (dx * nbvx + dz * nbvz) / d;
                    if (toward > 0.08f)
                    {
                        float depth = pushR - d;
                        float push = toward * (depth * 92f + bs * 4.2f);
                        float pvx = nbvx * push * dt;
                        float pvz = nbvz * push * dt;
                        BallVx += pvx;
                        BallVz += pvz;
                        float dv = (float)Math.Sqrt(pvx * pvx + pvz * pvz);
                        ImpulseBallRubber(Math.Min(1f, dv * 0.14f + bs * 0.055f));
                        TryKnockSound();
                    }
                }

                float nx = dx / d;
                float nz = dz / d;
                float pen = pushR - d;
                BallX += nx * pen * 0.5f;
                BallZ += nz * pen * 0.5f;
                BoyX -= nx * pen * 0.5f;
                BoyZ -= nz * pen * 0.5f;
                if (BoySpeedXZ > 0.22f && pen > 0.04f)
                    TryKnockSound();
            }
        }

        private void IntegrateBucket(float dt)
        {
            float fr = (float)Math.Exp(-1.85 * dt);
            BucketVx *= fr;
            BucketVz *= fr;
            BucketX += BucketVx * dt;
            BucketZ += BucketVz * dt;
            ApplyHorizontalObstacles(ref BucketX, ref BucketZ, BucketRadius, blockSandboxBorder: false);
            float dx = BucketX - BoyX;
            float dz = BucketZ - BoyZ;
            float d = (float)Math.Sqrt(dx * dx + dz * dz);
            const float br = 0.38f;
            if (d < br + 0.35f && d > 1e-4f)
            {
                float nx = dx / d;
                float nz = dz / d;
                float pen = br + 0.35f - d;
                BucketX += nx * pen * 0.55f;
                BucketZ += nz * pen * 0.55f;
                float bs = (float)Math.Sqrt(_boyVelX * _boyVelX + _boyVelZ * _boyVelZ);
                if (bs > 0.35f)
                {
                    float along = (nx * _boyVelX + nz * _boyVelZ) / bs;
                    if (along > 0.12f)
                    {
                        float shove = pen * 55f + bs * 2.8f;
                        BucketVx += nx * shove * along * dt;
                        BucketVz += nz * shove * along * dt;
                        TryKnockSound();
                    }
                }
            }
        }

        private void ResolveBallCrowImpulse()
        {
            const float crowMass = 1.65f;
            float dx = BallX - CrowX;
            float dz = BallZ - CrowZ;
            float dH = (float)Math.Sqrt(dx * dx + dz * dz);
            float ballH = BallRadius * BallSquashVisual;
            float dY = Math.Abs(CrowY - ballH);
            if (dH > 0.62f || dY > 1.05f || dH < 1e-4f)
                return;
            float nx = dx / dH;
            float nz = dz / dH;
            float rvx = BallVx - _crowVx;
            float rvz = BallVz - _crowVz;
            float relAlong = rvx * nx + rvz * nz;
            if (relAlong >= -0.04f)
                return;
            float invBall = 1f / BallMass;
            float invCrow = 1f / crowMass;
            float invSum = invBall + invCrow;
            const float restitution = 0.58f;
            float j = -(1f + restitution) * relAlong / invSum;
            BallVx += j * invBall * nx;
            BallVz += j * invBall * nz;
            _crowVx -= j * invCrow * nx;
            _crowVz -= j * invCrow * nz;
            ImpulseBallRubber(Math.Min(0.85f, Math.Abs(j) * 0.028f));
        }

        private void ResolveBallBucketElastic()
        {
            float dx = BallX - BucketX;
            float dz = BallZ - BucketZ;
            float d = (float)Math.Sqrt(dx * dx + dz * dz);
            float minD = BallRadius + BucketRadius;
            if (d >= minD)
                return;
            if (d < 1e-4f)
            {
                dx = 1e-3f;
                dz = 0f;
                d = 1e-3f;
            }

            float nx = dx / d;
            float nz = dz / d;
            float pen = minD - d;
            float invBall = 1f / BallMass;
            float invBucket = 1f / BucketMass;
            float invSum = invBall + invBucket;
            float shareBall = invBucket / invSum;
            float shareBucket = invBall / invSum;
            BallX += nx * pen * shareBall;
            BallZ += nz * pen * shareBall;
            BucketX -= nx * pen * shareBucket;
            BucketZ -= nz * pen * shareBucket;
            float rvx = BallVx - BucketVx;
            float rvz = BallVz - BucketVz;
            float relAlong = rvx * nx + rvz * nz;
            if (relAlong >= 0f)
                return;
            float j = -(1f + BallBucketRestitution) * relAlong / invSum;
            BallVx += j * invBall * nx;
            BallVz += j * invBall * nz;
            BucketVx -= j * invBucket * nx;
            BucketVz -= j * invBucket * nz;
            float tilt = Math.Min(24f, Math.Abs(j) * 0.05f);
            if (tilt > 0.35f)
                BucketTiltDeg = Math.Min(36f, BucketTiltDeg + tilt * 0.28f);
            ImpulseBallRubber(Math.Min(1.2f, Math.Abs(j) * 0.038f));
        }

        private void ResolveBoyObstacles()
        {
            const float pr = 0.42f;
            bool hit = ApplyHorizontalObstacles(ref BoyX, ref BoyZ, pr, blockSandboxBorder: false);
            if (hit && BoySpeedXZ > 0.22f)
                TryKnockSound();
        }

        private void TryKnockSound()
        {
            if (_knockSoundCooldown > 0f)
                return;
            Sounds.PlayKnock();
            _knockSoundCooldown = 0.34f;
        }

        private bool IsCrowCloseForCaw()
        {
            if (!CrowFlightAnimationEnabled)
                return false;
            float crowBoyH = (float)Math.Sqrt((CrowX - BoyX) * (CrowX - BoyX) + (CrowZ - BoyZ) * (CrowZ - BoyZ));
            if (crowBoyH < 3.6f && CrowY > 0.42f)
                return true;
            float nestX = Layout3D.NestWorldX;
            float nestZ = Layout3D.NestWorldZ;
            float boyNestD = Distance(BoyX, BoyZ, nestX, nestZ);
            float boySandD = Distance(BoyX, BoyZ, SandboxObject.CenterX, SandboxObject.CenterZ);
            bool inSwingZone = Distance(BoyX, BoyZ, Layout3D.SwingX, Layout3D.SwingZ) < 6.4f;
            bool inSandZone = boySandD < SandboxObject.SandRadius + 2.85f;
            bool inSlideZone = Distance(BoyX, BoyZ, Layout3D.SlideFootX, Layout3D.SlideFootZ) < 4.8f;
            bool harassOrbit = !inSwingZone && !inSandZone && !inSlideZone;
            return harassOrbit && boyNestD < 4.2f && crowBoyH < 3.2f && CrowY > 0.75f;
        }

        private void UpdateCrowProximityCaw(float dt)
        {
            bool near = IsCrowCloseForCaw();
            if (!near)
            {
                _crowWasNearBoyForCaw = false;
                _crowCawRepeatTimer = 0f;
                return;
            }

            if (!_crowWasNearBoyForCaw)
            {
                Sounds.PlayCrow();
                _crowWasNearBoyForCaw = true;
                _crowCawRepeatTimer = 10f;
                return;
            }

            _crowCawRepeatTimer -= dt;
            if (_crowCawRepeatTimer <= 0f)
            {
                Sounds.PlayCrow();
                _crowCawRepeatTimer = 10f;
            }
        }

        private static bool ApplyHorizontalObstacles(ref float px, ref float pz, float pr, bool blockSandboxBorder = true)
        {
            bool hit = false;
            PlayhouseObject.GetCollisionFootprint(out float hax, out float haz, out float hhw, out float hhd);
            hit |= CollideXZ.TryPushAabb(hax, haz, hhw, hhd, ref px, ref pz, pr);
            PlayhouseObject.GetSlideCollisionFootprint(out float sax, out float saz, out float shw, out float shd);
            hit |= CollideXZ.TryPushAabb(sax, saz, shw, shd, ref px, ref pz, pr);
            SwingSetObject.GetFrameCollisionHalfExtents(out float sHalfW, out float sHalfD);
            hit |= CollideXZ.TryPushAabb(Layout3D.SwingX, Layout3D.SwingZ, 2f * sHalfW, 2f * sHalfD, ref px, ref pz, pr);
            ClimbFrameObject.GetCollisionFootprint(out float cax, out float caz, out float chw, out float chd);
            hit |= CollideXZ.TryPushAabb(cax, caz, chw, chd, ref px, ref pz, pr);
            if (blockSandboxBorder)
                hit |= CollideXZ.TryPushSandboxRing(ref px, ref pz, pr);
            hit |= CollideXZ.TryPushCircle(Layout3D.FormerTreeX, Layout3D.FormerTreeZ, Layout3D.TreeTrunkCollisionRadiusWorld, ref px, ref pz, pr);
            hit |= FenceObject.PushStumpCollisions(ref px, ref pz, pr);
            hit |= BenchObject.PushBenchCollisions(ref px, ref pz, pr);
            return hit;
        }

        private void ResolveCrowObstacles(float dt)
        {
            float r = 0.35f;
            float preX = CrowX;
            float preZ = CrowZ;
            bool hit = ApplyHorizontalObstacles(ref CrowX, ref CrowZ, r, blockSandboxBorder: false);
            if (hit)
            {
                float rdx = CrowX - preX;
                float rdz = CrowZ - preZ;
                float rlen = (float)Math.Sqrt(rdx * rdx + rdz * rdz);
                if (rlen > 1e-4f)
                {
                    float nx = rdx / rlen;
                    float nz = rdz / rlen;
                    float vn = _crowVx * nx + _crowVz * nz;
                    if (vn < 0f)
                    {
                        _crowVx -= vn * nx;
                        _crowVz -= vn * nz;
                    }
                }

                _crowVx *= 0.58f;
                _crowVz *= 0.58f;
            }

            if (CrowY < 0.55f)
            {
                CrowY = 0.55f;
                hit = true;
                if (_crowVy < 0f)
                    _crowVy *= -0.38f;
                else
                    _crowVy *= 0.5f;
            }

            if (hit)
                TriggerCrowSquashPulse();
            _ = dt;
        }

        private void TriggerCrowSquashPulse()
        {
            CrowSquashX = 1.12f;
            CrowSquashY = 0.88f;
            CrowSquashZ = 1.08f;
        }

        private void SmoothCrowSquash(float dt)
        {
            CrowSquashX += (1f - CrowSquashX) * Math.Min(1f, dt * 8f);
            CrowSquashY += (1f - CrowSquashY) * Math.Min(1f, dt * 8f);
            CrowSquashZ += (1f - CrowSquashZ) * Math.Min(1f, dt * 8f);
        }

        private void ResolveBoyCrow(float dt)
        {
            const float boyApproxHeight = 0.78f;
            const float verticalReach = 1.05f;
            if (Math.Abs(CrowY - boyApproxHeight) > verticalReach)
                return;
            float dx = BoyX - CrowX;
            float dz = BoyZ - CrowZ;
            float d = (float)Math.Sqrt(dx * dx + dz * dz);
            const float minD = 1.02f;
            if (d >= minD || d < 1e-4f)
                return;
            float nx = dx / d;
            float nz = dz / d;
            float push = (minD - d) * 0.52f;
            BoyX += nx * push;
            BoyZ += nz * push;
            CrowX -= nx * push;
            CrowZ -= nz * push;
            BallVx += nx * 2f * dt;
            BallVz += nz * 2f * dt;
        }

        private void UpdateCrowBallInteraction(float dt)
        {
            float dx = BallX - CrowX;
            float dz = BallZ - CrowZ;
            float dH = (float)Math.Sqrt(dx * dx + dz * dz);
            float ballH = BallRadius * BallSquashVisual;
            float dY = Math.Abs(CrowY - ballH);
            if (dH < 0.78f && dY < 1.05f)
            {
                _peckTimer += dt;
                if (_peckTimer > 0.26f)
                {
                    _peckTimer = 0f;
                    _squashTarget = 0.64f + 0.07f * (float)Math.Sin(_storyClock * 19f);
                    float nx = dx / (dH + 0.01f);
                    float nz = dz / (dH + 0.01f);
                    BallVx += nx * 3.2f;
                    BallVz += nz * 3.2f;
                    ImpulseBallRubber(0.42f);
                }
            }
            else
            {
                _squashTarget = 1f;
                _peckTimer += dt;
            }
        }

        private void ClampBall()
        {
            float lim = InnerBound - BallRadius;
            const float wallE = 0.58f;
            ClampBallAxis(ref BallX, ref BallVx, lim, wallE);
            ClampBallAxis(ref BallZ, ref BallVz, lim, wallE);
        }

        private void ClampBallAxis(ref float pos, ref float vel, float lim, float wallE)
        {
            if (pos > lim)
            {
                pos = lim;
                ImpulseBallRubber(Math.Min(1f, Math.Abs(vel) * 0.11f));
                vel *= -wallE;
            }
            else if (pos < -lim)
            {
                pos = -lim;
                ImpulseBallRubber(Math.Min(1f, Math.Abs(vel) * 0.11f));
                vel *= -wallE;
            }
        }

        private void ClampBucket()
        {
            float lim = InnerBound - 0.5f;
            if (BucketX > lim)
            {
                BucketX = lim;
                BucketVx *= -0.28f;
            }

            if (BucketX < -lim)
            {
                BucketX = -lim;
                BucketVx *= -0.28f;
            }

            if (BucketZ > lim)
            {
                BucketZ = lim;
                BucketVz *= -0.28f;
            }

            if (BucketZ < -lim)
            {
                BucketZ = -lim;
                BucketVz *= -0.28f;
            }
        }

        private static void Clamp(ref float x, ref float z, float lim)
        {
            if (x > lim)
                x = lim;
            if (x < -lim)
                x = -lim;
            if (z > lim)
                z = lim;
            if (z < -lim)
                z = -lim;
        }

        private static float SmoothStep(float a, float b, float t)
        {
            if (t <= 0f)
                return a;
            if (t >= 1f)
                return b;
            float u = t * t * (3f - 2f * t);
            return a + (b - a) * u;
        }

        private static float Distance(float ax, float az, float bx, float bz)
        {
            float dx = ax - bx;
            float dz = az - bz;
            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        private const float BoySpeed = 6.2f;
        private const float CrowMaxVelH = 12.5f;
        private const float CrowMaxVelV = 6.2f;
        private const float CrowSteer = 3.15f;
        private const float CrowManualAccelH = 48f;
        private const float CrowManualAccelV = 32f;

        private void PollCrowManual(float dt)
        {
            bool any = CrowKeys.AnyManualKeyDown;
            if (any)
                _manualCrowTimer = 2.2f;
            else
                _manualCrowTimer = Math.Max(0f, _manualCrowTimer - dt);
        }

        private void UpdateSwing(float dt)
        {
            float attach = CrowOnSwing01;
            _swingPhase += dt * (1.05f + attach * 0.35f);
            float amp = 0.36f + attach * 0.26f;
            float balance = attach * 0.16f * (float)Math.Sin(_swingPhase * 0.65f);
            SwingAngle = (float)Math.Sin(_swingPhase) * amp + balance;
        }

        private float ComputeCrowOnSwingTarget()
        {
            SwingSetObject.GetSeatWorld(Layout3D.SwingX, Layout3D.SwingZ, SwingAngle, out float sx, out float sy, out float sz);
            float dx = CrowX - sx;
            float dz = CrowZ - sz;
            float dy = CrowY - (sy + 0.12f);
            float d = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
            if (d < 0.55f && CrowY < sy + 0.65f)
                return 1f;
            if (d < 1.1f)
                return 0.35f;
            return 0f;
        }

        private void ApplyBoyKeyboard(float dt)
        {
            ArrowWalk.ReadCardinalAxes(out float ix, out float iz);
            float len = (float)Math.Sqrt(ix * ix + iz * iz);
            if (len > 1e-3f)
            {
                ix /= len;
                iz /= len;
            }

            _boyVelX = ix * BoySpeed;
            _boyVelZ = iz * BoySpeed;
            BoyX += _boyVelX * dt;
            BoyZ += _boyVelZ * dt;
            if (len > 0.05f)
                _boyFacingYaw = (float)(Math.Atan2(ix, iz) + Math.PI);
        }

        private void ApplyCrowMotion(float dt, float swingAngleNow)
        {
            if (_manualCrowTimer > 0f)
            {
                CrowKeys.ReadManualSteering(out float fx, out float fz, out float fy);
                _crowVx += fx * CrowManualAccelH * dt;
                _crowVz += fz * CrowManualAccelH * dt;
                _crowVy += fy * CrowManualAccelV * dt;
                ClampCrowVelocity();
                return;
            }

            if (!CrowFlightAnimationEnabled)
            {
                float nx = Layout3D.NestWorldX;
                float ny = Layout3D.NestWorldY + 0.22f;
                float nz = Layout3D.NestWorldZ;
                float k = Math.Min(1f, dt * 2.4f);
                CrowX += (nx - CrowX) * k;
                CrowY += (ny - CrowY) * k;
                CrowZ += (nz - CrowZ) * k;
                float damp = (float)Math.Exp(-5.5 * dt);
                _crowVx *= damp;
                _crowVy *= damp;
                _crowVz *= damp;
                return;
            }

            if (!SceneAnimationsEnabled)
            {
                float damp = (float)Math.Exp(-5.5 * dt);
                _crowVx *= damp;
                _crowVy *= damp;
                _crowVz *= damp;
                return;
            }

            Vector3 target = ComputeReactiveCrowTarget(dt, swingAngleNow);
            SteerCrowToward(target, dt);
            ApplyReactiveCrowNarrative(dt);
        }

        private void IntegrateCrowPosition(float dt)
        {
            if (_manualCrowTimer > 0f)
            {
                CrowX += _crowVx * dt;
                CrowY += _crowVy * dt;
                CrowZ += _crowVz * dt;
                return;
            }

            if (!SceneAnimationsEnabled)
                return;
            if (!CrowFlightAnimationEnabled)
                return;
            CrowX += _crowVx * dt;
            CrowY += _crowVy * dt;
            CrowZ += _crowVz * dt;
        }

        private void SteerCrowToward(Vector3 target, float dt)
        {
            float dx = target.X - CrowX;
            float dy = target.Y - CrowY;
            float dz = target.Z - CrowZ;
            float dh = (float)Math.Sqrt(dx * dx + dz * dz);
            float desiredVx = 0f, desiredVz = 0f;
            if (dh > 0.07f)
            {
                desiredVx = dx / dh * CrowMaxVelH;
                desiredVz = dz / dh * CrowMaxVelH;
            }

            float desiredVy = 0f;
            if (dy > 0.06f)
                desiredVy = Math.Min(CrowMaxVelV, dy * 2.05f);
            else if (dy < -0.06f)
                desiredVy = Math.Max(-CrowMaxVelV, dy * 2.05f);

            float s = Math.Min(1f, CrowSteer * dt);
            _crowVx += (desiredVx - _crowVx) * s;
            _crowVy += (desiredVy - _crowVy) * s;
            _crowVz += (desiredVz - _crowVz) * s;
            ClampCrowVelocity();
        }

        private void ClampCrowVelocity()
        {
            float h2 = _crowVx * _crowVx + _crowVz * _crowVz;
            float maxH = CrowMaxVelH;
            if (h2 > maxH * maxH && h2 > 1e-6f)
            {
                float inv = maxH / (float)Math.Sqrt(h2);
                _crowVx *= inv;
                _crowVz *= inv;
            }

            if (_crowVy > CrowMaxVelV)
                _crowVy = CrowMaxVelV;
            else if (_crowVy < -CrowMaxVelV)
                _crowVy = -CrowMaxVelV;
        }

        private Vector3 ComputeReactiveCrowTarget(float dt, float swingAngleNow)
        {
            _ballOrbitPhase += dt * 0.62f;
            float u = _ballOrbitPhase - (float)Math.Floor(_ballOrbitPhase);
            float boySwingD = Distance(BoyX, BoyZ, Layout3D.SwingX, Layout3D.SwingZ);
            float boySandD = Distance(BoyX, BoyZ, SandboxObject.CenterX, SandboxObject.CenterZ);
            float boySlideD = Distance(BoyX, BoyZ, Layout3D.SlideFootX, Layout3D.SlideFootZ);
            float sandZone = SandboxObject.SandRadius + 2.85f;

            if (boySwingD < 6.4f)
            {
                SwingSetObject.GetSeatWorld(Layout3D.SwingX, Layout3D.SwingZ, swingAngleNow, out float seatX, out float seatY, out float seatZ);
                float dSeatH = (float)Math.Sqrt((CrowX - seatX) * (CrowX - seatX) + (CrowZ - seatZ) * (CrowZ - seatZ));
                if (dSeatH > 2.35f || CrowY > seatY + 1.85f)
                    return new Vector3(seatX, seatY + 2.15f + (float)Math.Sin(_storyClock * 2.1f) * 0.12f, seatZ);
                return new Vector3(seatX, seatY + 0.28f, seatZ);
            }

            if (boySandD < sandZone)
            {
                float ballH = BallRadius * BallSquashVisual;
                float ox = BallOrbitSplineX.Evaluate(u);
                float oy = BallOrbitSplineY.Evaluate(u);
                float oz = BallOrbitSplineZ.Evaluate(u);
                return new Vector3(BallX + ox, ballH + 0.48f + oy * 0.95f, BallZ + oz);
            }

            if (boySlideD < 4.8f)
                return new Vector3(Layout3D.SlideFootX - 0.55f, 1.52f + (float)Math.Sin(_storyClock * 2.4f) * 0.08f, Layout3D.SlideFootZ + 0.45f);

            float ang = _storyClock * 0.88f;
            float rad = 3.35f;
            return new Vector3(BoyX + (float)Math.Cos(ang) * rad, 1.38f + (float)Math.Sin(_storyClock * 1.35f) * 0.28f, BoyZ + (float)Math.Sin(ang) * rad);
        }

        private void ApplyReactiveCrowNarrative(float dt)
        {
            float nestX = Layout3D.NestWorldX;
            float nestZ = Layout3D.NestWorldZ;
            float boyNestD = Distance(BoyX, BoyZ, nestX, nestZ);
            float boySandD = Distance(BoyX, BoyZ, SandboxObject.CenterX, SandboxObject.CenterZ);
            float sandZone = SandboxObject.SandRadius + 2.2f;

            if (!_bucketStolenOnce && boySandD < sandZone)
            {
                float d = Distance(CrowX, CrowZ, BucketX, BucketZ);
                if (d < 1.15f && CrowY < 1.35f)
                {
                    _bucketStolenOnce = true;
                    float nx = BucketX - CrowX;
                    float nz = BucketZ - CrowZ;
                    float nh = (float)Math.Sqrt(nx * nx + nz * nz);
                    if (nh > 1e-3f)
                    {
                        nx /= nh;
                        nz /= nh;
                    }

                    BucketVx += nx * 4.2f;
                    BucketVz += nz * 3.6f;
                    BucketTiltDeg = 28f;
                    Particles.BurstFeathers(CrowX, CrowY, CrowZ, 18);
                }
            }

            bool inSwingZone = Distance(BoyX, BoyZ, Layout3D.SwingX, Layout3D.SwingZ) < 6.4f;
            bool inSandZone = boySandD < SandboxObject.SandRadius + 2.85f;
            bool inSlideZone = Distance(BoyX, BoyZ, Layout3D.SlideFootX, Layout3D.SlideFootZ) < 4.8f;
            bool harassOrbit = !inSwingZone && !inSandZone && !inSlideZone;

            if (harassOrbit && boyNestD < 5.8f && !ArrowWalk.AnyArrowDown)
            {
                float bx = nestX - BoyX;
                float bz = nestZ - BoyZ;
                float bl = (float)Math.Sqrt(bx * bx + bz * bz);
                if (bl > 0.18f)
                {
                    bx /= bl;
                    bz /= bl;
                    BoyX += bx * 2.6f * dt;
                    BoyZ += bz * 2.6f * dt;
                    _boyFacingYaw = (float)(Math.Atan2(bx, bz) + Math.PI);
                }
            }

            float crowBoyH = (float)Math.Sqrt((CrowX - BoyX) * (CrowX - BoyX) + (CrowZ - BoyZ) * (CrowZ - BoyZ));
            if (harassOrbit && boyNestD < 2.75f && crowBoyH < 2.4f && CrowY > 0.95f)
                BoyYOffset = Math.Min(1.35f, BoyYOffset + dt * 1.05f);
            else
                BoyYOffset *= 1f - Math.Min(1f, dt * 0.88f);
        }

        public void ResetObjectTransforms()
        {
            BoyGeomYawDeg = 0f;
            BoyGeomScale = 1f;
            CrowGeomYawDeg = 0f;
            CrowGeomScale = 1f;
        }

        public void ResetLightToDefault() =>
            LightLevel = 1f;

        public void AdjustBoyGeomYaw(float deltaDeg) =>
            BoyGeomYawDeg = NormalizeYawDeg(BoyGeomYawDeg + deltaDeg);

        public void AdjustBoyGeomScale(float delta) =>
            BoyGeomScale = Math.Max(0.55f, Math.Min(1.85f, BoyGeomScale + delta));

        public void ApplyBoyCombinedTransform()
        {
            BoyGeomYawDeg = NormalizeYawDeg(BoyGeomYawDeg + 18f);
            BoyGeomScale = Math.Max(0.55f, Math.Min(1.85f, BoyGeomScale * 1.12f));
            BoyYOffset = Math.Min(1.35f, BoyYOffset + 0.12f);
        }

        public void AdjustCrowGeomYaw(float deltaDeg) =>
            CrowGeomYawDeg = NormalizeYawDeg(CrowGeomYawDeg + deltaDeg);

        public void AdjustCrowGeomScale(float delta) =>
            CrowGeomScale = Math.Max(0.55f, Math.Min(1.85f, CrowGeomScale + delta));

        public void ApplyCrowCombinedTransform()
        {
            CrowGeomYawDeg = NormalizeYawDeg(CrowGeomYawDeg - 14f);
            CrowGeomScale = Math.Max(0.55f, Math.Min(1.85f, CrowGeomScale * 1.09f));
        }

        public void AdjustLightLevel(float delta) =>
            LightLevel = Math.Max(0.35f, Math.Min(1.85f, LightLevel + delta));

        public void ApplyObjectYawFromMouseDragBoy(float deltaPixels) =>
            AdjustBoyGeomYaw(deltaPixels * 0.22f);

        public void ApplyObjectYawFromMouseDragCrow(float deltaPixels) =>
            AdjustCrowGeomYaw(-deltaPixels * 0.22f);

        private static float NormalizeYawDeg(float a)
        {
            while (a > 180f)
                a -= 360f;
            while (a < -180f)
                a += 360f;
            return a;
        }

        private readonly struct Vector3
        {
            public Vector3(float x, float y, float z)
            {
                X = x;
                Y = y;
                Z = z;
            }

            public float X { get; }
            public float Y { get; }
            public float Z { get; }
        }
    }
}