using System.Collections.Generic;

namespace Timers.Core
{
    public static class TimerManager
    {
        private static readonly List<Timer> timerList = new();
        private static readonly List<Timer> sweepList = new();

        public static void RegisterTimer(Timer timer)
        {
            if (!timerList.Contains(timer))
                timerList.Add(timer);
        }

        public static void UnregisterTimer(Timer timer)
        {
            if (timerList.Contains(timer))
                timerList.Remove(timer);
        }

        public static void UpdateTimers()
        {
            if (timerList.Count == 0)
                return;

            RefreshSweeps();
            for (int i = sweepList.Count - 1; i >= 0; i--)
                sweepList[i].Tick();
        }

        public static void Clear()
        {
            RefreshSweeps();
            for (int i = sweepList.Count - 1; i >= 0; i--)
                sweepList[i].Dispose();

            timerList.Clear();
            sweepList.Clear();
        }

        private static void RefreshSweeps()
        {
            sweepList.Clear();
            sweepList.AddRange(timerList);
        }
    }
}
