using System;
using UnityEngine;
using Timers.Core;

namespace Timers
{
    /// <summary>
    /// Timer that ticks at a specific frequency. (N times per second)
    /// </summary>
    public class FrequencyTimer : Timer
    {
        public Action OnTick = delegate { };

        public int TicksPerSecond { get; private set; }
        public override bool IsFinished => !IsRunning;

        private float timeThreshold;

        public FrequencyTimer(int ticksPerSecond) : base(0.0f)
        {
            CalculateTimeThreshold(ticksPerSecond);
        }

        public override void Tick()
        {
            if (!IsRunning)
                return;

            if (CurrentTime >= timeThreshold)
            {
                CurrentTime -= timeThreshold;
                OnTick.Invoke();
            }

            if (CurrentTime < timeThreshold)
                CurrentTime += Time.deltaTime;
        }

        public override void Reset()
        {
            CurrentTime = 0.0f;
        }

        public void Reset(int newTicksPerSecond)
        {
            CalculateTimeThreshold(newTicksPerSecond);
            Reset();
        }

        private void CalculateTimeThreshold(int ticksPerSecond)
        {
            TicksPerSecond = ticksPerSecond;
            timeThreshold = 1.0f / TicksPerSecond;
        }
    }
}
