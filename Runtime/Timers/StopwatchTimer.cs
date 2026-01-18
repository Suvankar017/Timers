using UnityEngine;
using Timers.Core;

namespace Timers
{
    /// <summary>
    /// Timer that counts up from zero to infinity.  Great for measuring durations.
    /// </summary>
    public class StopwatchTimer : Timer
    {
        public override bool IsFinished => false;

        public StopwatchTimer() : base(0.0f) { }

        public override void Tick()
        {
            if (!IsRunning)
                return;

            CurrentTime += Time.deltaTime;
        }
    }
}
