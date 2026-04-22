namespace project_PRI122_Smirnov
{
    public sealed class DragLook
    {
        public bool IsDragging { get; set; }
        public int LastX { get; set; }
        public int LastY { get; set; }

        public void BeginDrag(int x, int y)
        {
            IsDragging = true;
            LastX = x;
            LastY = y;
        }

        public void EndDrag() => IsDragging = false;
        public void MoveTo(int x, int y, FlyCamera camera)
        {
            if (!IsDragging)
                return;
            int dx = x - LastX;
            int dy = y - LastY;
            LastX = x;
            LastY = y;
            camera.AddLookDelta(dx, dy);
        }
    }
}