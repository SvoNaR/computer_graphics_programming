namespace project_PRI122_Smirnov
{
    public sealed class BoyWalk
    {
        private float _x;
        private float _y;
        private float _walkPhase;

        public float X => _x;
        public float Y => _y;
        public float WalkPhase => _walkPhase;

        public BoyWalk()
        {
            Reset();
        }

        public void Reset()
        {
            _x = Layout2D.BoyStartX;
            _y = Layout2D.BoyStartY;
            _walkPhase = 0f;
        }

        public void Update(float deltaSeconds)
        {
            const float speed = 38f;
            ArrowWalk.ReadCardinalAxes(out float dx, out float dy);
            if (dx != 0f || dy != 0f)
            {
                float len = (float)System.Math.Sqrt(dx * dx + dy * dy);
                dx /= len;
                dy /= len;
                _x += dx * speed * deltaSeconds;
                _y += dy * speed * deltaSeconds;
                _walkPhase += deltaSeconds * 9f;
            }

            float halfW = Layout2D.BoyAnchorHalfW;
            if (_x < Layout2D.WalkXMin)
                _x = Layout2D.WalkXMin;
            if (_x > Layout2D.WalkXMax)
                _x = Layout2D.WalkXMax;
            if (_y < Layout2D.WalkYMin)
                _y = Layout2D.WalkYMin;
            if (_y > Layout2D.WalkYMax)
                _y = Layout2D.WalkYMax;
            BlockTreeTrunk(halfW);
        }

        private void BlockTreeTrunk(float halfW)
        {
            float lx = Layout2D.TreeTrunkLeft;
            float ty = Layout2D.TreeTrunkTop;
            float tw = Layout2D.TreeTrunkW;
            float th = Layout2D.TreeTrunkH;
            float trunkBottom = ty + th;
            if (_y + Layout2D.BoySpriteBottomDy < ty || _y + Layout2D.BoySpriteTopDy > trunkBottom)
                return;
            if (_x + halfW > lx && _x - halfW < lx + tw)
            {
                float mid = lx + tw * 0.5f;
                if (_x < mid)
                    _x = lx - halfW - 0.2f;
                else
                    _x = lx + tw + halfW + 0.2f;
            }
        }
    }
}
