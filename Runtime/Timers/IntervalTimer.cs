using System;
using UnityEngine;
using Timers.Core;

namespace Timers
{
    /// <summary>
    /// Countdown timer that fires an event every interval until completion.
    /// </summary>
    public class IntervalTimer : Timer
    {
        public Action OnInterval = delegate { };

        public override bool IsFinished => CurrentTime <= 0.0f;

        private readonly float interval;
        private float nextInterval;

        public IntervalTimer(float totalTime, float intervalSeconds) : base(totalTime)
        {
            interval = intervalSeconds;
            nextInterval = totalTime - interval;
        }

        public override void Tick()
        {
            if (!IsRunning)
                return;

            if (CurrentTime > 0.0f)
            {
                CurrentTime -= Time.deltaTime;

                // Fire interval events as long as thresholds are crossed
                while (CurrentTime <= nextInterval && nextInterval >= 0.0f)
                {
                    OnInterval.Invoke();
                    nextInterval -= interval;
                }
            }

            if (CurrentTime <= 0.0f)
            {
                CurrentTime = 0.0f;
                Stop();
            }
        }

        public override void Reset()
        {
            base.Reset();
            nextInterval = initialTime - interval;
        }

        public override void Reset(float newTime)
        {
            base.Reset(newTime);
            nextInterval = initialTime - interval;
        }
    }
}
