using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Timing
{
    /// <summary>
    /// Timer to track the passage of time for a specific duration, and invoke an event when finished.<br/>
    /// Can be configured to use unscaled time, which is unaffected by <see cref="Time.TimeScale"/>.<br/>
    /// When a timer is no longer needed, it should be disposed of using the <see cref="Dispose"/> method to prevent memory leaks and improve performance.<br/>
    /// Can be used for things like cooldowns, delayed actions, or any other time-based events in a game.<br/>
    /// </summary>
    public class Timer
    {
        /// <summary>
        /// List of timers to be updated by the engine.<br/>
        /// </summary>
        private static readonly List<Timer> activeTimers = [];

        /// <summary>
        /// Time (in seconds) remaining until the timer finishes.<br/>
        /// </summary>
        private float timeLeft;

        /// <summary>
        /// The duration (in seconds) of the timer.<br/>
        /// Once the timer is started, it will count down from this value to 0,<br/>
        /// at which point it will stop and invoke the <see cref="OnFinished"/> event.<br/>
        /// </summary>
        public float Duration { get; private set; }

        /// <summary>
        /// Whether the <see cref="Timer"/> is currently running.<br/>
        /// </summary>
        public bool Running { get; private set; }

        /// <summary>
        /// Whether to use unscaled time for the timer.<br/>
        /// Unscaled time is not affected by <see cref="Time.TimeScale"/>, 
        /// and is therefore unaffected by time scaling effects such as slow motion.<br/>
        /// </summary>
        public bool UseUnscaledTime { get; private set; }

        /// <summary>
        /// Whether to automatically call the <see cref="Dispose"/> method when the timer finishes,<br/>
        /// which will stop the timer and unsubscribe all event handlers from the <see cref="OnFinished"/> event.<br/>
        /// </summary>
        public bool AutoDisposeOnFinish { get; private set; }

        /// <summary>
        /// An event handler for when the timer finishes counting down to 0, or is stopped manually.<br/>
        /// </summary>
        public event Action? OnFinished;

        /// <summary>
        /// Creates a new timer object, with the specified duration and time scaling behavior.<br/>
        /// </summary>
        /// <param name="duration">The duration (in seconds) of the timer.</param>
        /// <param name="useUnscaledTime">Whether to use unscaled time for the timer, which is unaffected by <see cref="Time.TimeScale"/>.</param>
        /// <param name="autoDisposeOnFinish">Whether to automatically dispose of the timer when it finishes.</param>
        public Timer(float duration, bool useUnscaledTime = false, bool autoDisposeOnFinish = false)
        {
            Duration = duration;
            UseUnscaledTime = useUnscaledTime;
            AutoDisposeOnFinish = autoDisposeOnFinish;
            activeTimers.Add(this);
        }

        /// <summary>
        /// Start the timer
        /// </summary>
        public void Start()
        {
            Running = true;
            timeLeft = Duration;
        }

        /// <summary>
        /// Stops the timer without changing the time left, allowing it to be resumed later with the <see cref="Resume"/> method.<br/>
        /// </summary>
        public void Pause()
        {
            Running = false;
        }

        /// <summary>
        /// Resumes the timer with the same time left as when it was paused with the <see cref="Pause"/> method.<br/>
        /// </summary>
        public void Resume()
        {
            Running = true;
        }

        /// <summary>
        /// Stop the timer, invoking the <see cref="OnFinished"/> event.<br/>
        /// </summary>
        public void Stop()
        {
            Running = false;
            timeLeft = 0;
            OnFinished?.Invoke();
            if (AutoDisposeOnFinish)
                Dispose();
        }

        /// <summary>
        /// Reset the timer to have its full duration again, without invoking the <see cref="OnFinished"/> event.<br/>
        /// If the timer is not running, this will not start it, but will simply reset the time left to the full duration.<br/>
        /// </summary>
        public void Reset()
        {
            timeLeft = Duration;
        }

        /// <summary>
        /// Stops the timer, invoking the <see cref="OnFinished"/> event, and unsubscribes all event handlers from the <see cref="OnFinished"/> event.<br/>
        /// When the timer is disposed, it will no longer be updated, and the <see cref="OnFinished"/> event will no longer be invoked.<br/>
        /// </summary>
        public void Dispose()
        {
            Stop();
            OnFinished = null;
            activeTimers.Remove(this);
        }

        /// <summary>
        /// Updates the timer, checking for finishing conditions and invoking the <see cref="OnFinished"/> event if necessary.<br/>
        /// </summary>
        internal void Update()
        {
            if (!Running)
                return;
            
            timeLeft -= UseUnscaledTime ? Time.DeltaTimeUnscaled : Time.DeltaTime;
            
            if (timeLeft <= 0)
                Stop();
        }

        /// <summary>
        /// Updates all timers tracked by the <see cref="Timer"/> class.<br/>
        /// </summary>
        internal static void UpdateAll()
        {
            // Iterate backwards through the list of active timers to safely handle timers that may be disposed during the update process.
            for (int i = activeTimers.Count - 1; i >= 0; i--)
            {
                activeTimers[i].Update();
            }
        }
    }
}
