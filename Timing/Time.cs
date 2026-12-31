using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.GameObjects;
using TCEngine.SceneManagement;

namespace TCEngine.Timing
{
    /// <summary>
    /// Class for keeping track of time.
    /// </summary>
    public static class Time
    {
        /// <summary>
        /// The time between this frame and the last frame, in seconds.<br/>
        /// Scaled by <see cref="TimeScale"/>.<br/>
        /// </summary>
        public static float DeltaTime { get; internal set; }

        /// <summary>
        /// The real time between this frame and the last frame, in seconds.<br/>
        /// Not scaled by <see cref="TimeScale"/>.<br/>
        /// Useful for things that should not be affected by time scaling, such as UI animations or input handling.<br/>
        /// </summary>
        public static float DeltaTimeUnscaled { get; internal set; }

        /// <summary>
        /// The elapsed time in seconds since game startup.<br/>
        /// Scaled by <see cref="TimeScale"/>.<br/>
        /// </summary>
        public static float ElapsedTime { get; internal set; }
        
        /// <summary>
        /// The elapsed real time in seconds since game startup.<br/>
        /// Not scaled by <see cref="TimeScale"/>.<br/>
        /// </summary>
        public static float ElapsedTimeUnscaled { get; internal set; }

        private static float timeScale = 1f;
        /// <summary>
        /// Multiplier affecting <see cref="DeltaTime"/> and <see cref="ElapsedTime"/>.<br/>
        /// 1 -> normal time, 0.5 -> half speed, 2 -> double speed, 0 -> paused.<br/>
        /// </summary>
        public static float TimeScale
        {
            get => timeScale;
            set
            {
                if (value < 0f)
                {
                    Debug.LogWarning("TimeScale cannot be negative. Setting to 0.");
                    timeScale = 0f;
                }
                else
                {
                    timeScale = value;
                }
                UpdateSoundPitches();
            }
        }

        internal static void Update()
        {
            float frameTime = Raylib.GetFrameTime();
            DeltaTime = frameTime * TimeScale;
            DeltaTimeUnscaled = frameTime;
            ElapsedTime += DeltaTime;
            ElapsedTimeUnscaled += DeltaTimeUnscaled;
        }

        internal static void UpdateSoundPitches()
        {
            Debug.LogInfo("Time.cs UpdateSoundPitches()");
            SceneManager.UpdateSoundPitches();
        }
    }
}
