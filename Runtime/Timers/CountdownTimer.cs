using UnityEngine;
using Timers.Core;

namespace Timers
{
    /// <summary>
    /// Timer that counts down from a specific value to zero.
    /// </summary>
    public class CountdownTimer : Timer
    {
        public override bool IsFinished => CurrentTime <= 0.0f;

        public CountdownTimer(float value) : base(value) { }

        public override void Tick()
        {
            if (!IsRunning)
                return;

            if (CurrentTime > 0.0f)
                CurrentTime -= Time.deltaTime;

            if (CurrentTime <= 0.0f)
                Stop();
        }
    }
}
