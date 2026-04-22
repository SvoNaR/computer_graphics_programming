using System;
using System.Windows.Forms;

namespace project_PRI122_Smirnov
{
    internal static class KeyEdge
    {
        public static void OnPress(Keys key, ref bool wasDown, Action action)
        {
            bool d = KeyState.IsKeyDown(key);
            if (d && !wasDown)
                action();
            wasDown = d;
        }
    }
}
