using System;

namespace Timers.Core
{
    public abstract class Timer : IDisposable
    {
        public Action OnTimerStart = delegate { };
        public Action OnTimerStop = delegate { };

        public float CurrentTime { get; protected set; }
        public bool IsRunning { get; protected set; }
        public float Progress
        {
            get
            {
                float ratio = CurrentTime / initialTime;
                return (ratio > 1.0f) ? 1.0f : ((ratio < 0.0f) ? 0.0f : ratio);
            }
        }

        protected float initialTime;
        private bool disposed;

        protected Timer(float time)
        {
            initialTime = time;
        }
        ~Timer()
        {
            Dispose(false);
        }

        public void Start()
        {
            CurrentTime = initialTime;
            if (IsRunning)
                return;

            IsRunning = true;
            TimerManager.RegisterTimer(this);
            OnTimerStart.Invoke();
        }

        public void Stop()
        {
            if (!IsRunning)
                return;

            IsRunning = false;
            TimerManager.UnregisterTimer(this);
            OnTimerStop.Invoke();
        }

        public abstract bool IsFinished { get; }
        public abstract void Tick();

        public void Resume() => IsRunning = true;
        public void Pause() => IsRunning = false;

        public virtual void Reset() => CurrentTime = initialTime;
        public virtual void Reset(float newTime)
        {
            initialTime = newTime;
            Reset();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
                TimerManager.UnregisterTimer(this);

            disposed = true;
        }
    }
}
