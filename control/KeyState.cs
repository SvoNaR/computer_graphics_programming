using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace project_PRI122_Smirnov
{
    internal static class KeyState
    {
        private const int VkControl = 0x11;
        private const int VkShift = 0x10;
        private const int VkMenu = 0x12;
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
        public static bool IsKeyDown(Keys key)
        {
            return (GetAsyncKeyState((int)key) & 0x8000) != 0;
        }

        public static bool IsControlDown()
        {
            return (GetAsyncKeyState(VkControl) & 0x8000) != 0;
        }

        public static bool IsShiftDown()
        {
            return (GetAsyncKeyState(VkShift) & 0x8000) != 0;
        }

        public static bool IsAltDown()
        {
            return (GetAsyncKeyState(VkMenu) & 0x8000) != 0;
        }
    }
}