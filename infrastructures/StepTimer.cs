using System.Diagnostics;

namespace project_PRI122_Smirnov
{
    public sealed class StepTimer
    {
        private readonly Stopwatch _watch = Stopwatch.StartNew();
        private const float MaxDeltaSeconds = 0.08f;
        public float Tick()
        {
            float dt = (float)_watch.Elapsed.TotalSeconds;
            _watch.Restart();
            if (dt > MaxDeltaSeconds)
                dt = MaxDeltaSeconds;
            return dt;
        }
    }
}