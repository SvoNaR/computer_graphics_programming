using System.Windows.Forms;

namespace project_PRI122_Smirnov
{
    public sealed class FlyMove
    {
        public void Apply(FlyCamera camera, float deltaSeconds, float moveSpeed)
        {
            float f = 0, r = 0, u = 0;
            if (KeyState.IsKeyDown(Keys.W))
                f += 1f;
            if (KeyState.IsKeyDown(Keys.S))
                f -= 1f;
            if (KeyState.IsKeyDown(Keys.D))
                r -= 1f;
            if (KeyState.IsKeyDown(Keys.A))
                r += 1f;
            if (KeyState.IsKeyDown(Keys.Space))
                u += 1f;
            if (KeyState.IsControlDown())
                u -= 1f;
            float scale = moveSpeed * deltaSeconds;
            camera.MoveAlongView(f, r, u, scale);
        }
    }
}
