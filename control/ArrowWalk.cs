using System.Windows.Forms;

namespace project_PRI122_Smirnov
{
    internal static class ArrowWalk
    {
        public static void ReadCardinalAxes(out float dx, out float dy)
        {
            dx = 0f;
            dy = 0f;
            if (KeyState.IsKeyDown(Keys.Left))
                dx -= 1f;
            if (KeyState.IsKeyDown(Keys.Right))
                dx += 1f;
            if (KeyState.IsKeyDown(Keys.Up))
                dy -= 1f;
            if (KeyState.IsKeyDown(Keys.Down))
                dy += 1f;
        }

        public static bool AnyArrowDown =>
            KeyState.IsKeyDown(Keys.Left) || KeyState.IsKeyDown(Keys.Right) ||
            KeyState.IsKeyDown(Keys.Up) || KeyState.IsKeyDown(Keys.Down);

        public static bool HorizontalArrowsDown =>
            KeyState.IsKeyDown(Keys.Left) || KeyState.IsKeyDown(Keys.Right);
    }
}
