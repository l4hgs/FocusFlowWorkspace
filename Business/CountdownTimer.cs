using System;

namespace FocusFlowWorkspace.Business
{
    public class CountdownTimer
    {
        public TimeSpan Remaining { get; private set; }
        public bool IsRunning { get; private set; }

        public event EventHandler Updated;
        public event EventHandler Finished; // New event for transitions

        public void Set(TimeSpan duration)
        {
            Remaining = duration;
            Updated?.Invoke(this, EventArgs.Empty);
        }

        public void Start() => IsRunning = true;
        public void Stop() => IsRunning = false;

        public void Tick()
        {
            if (!IsRunning) return;

            if (Remaining > TimeSpan.Zero)
            {
                Remaining = Remaining.Subtract(TimeSpan.FromSeconds(1));
                Updated?.Invoke(this, EventArgs.Empty);

                // Check immediately after subtracting
                if (Remaining == TimeSpan.Zero)
                {
                    IsRunning = false;
                    Finished?.Invoke(this, EventArgs.Empty); // Trigger the transition
                }
            }
        }

        public void Reset(TimeSpan originalDuration)
        {
            Stop();
            Set(originalDuration);
        }
    }
}