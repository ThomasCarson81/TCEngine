using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.GameObjects;
using TCEngine.Timing;
using Timer = TCEngine.Timing.Timer;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// The base class from which all type of animator component should inherit
    /// </summary>
    public abstract class Animator : Component
    {
        /// <summary>
        /// The number of currently active animations in the game.
        /// </summary>
        public static int ActiveAnimations { get; protected set; } = 0;
        /// <summary>
        /// Whether to use unscaled time, which is unaffected by <see cref="Timing.Time.TimeScale"/>, for this animation.<br/>
        /// </summary>
        public bool UseUnscaledTime { get; protected set; } = false;
        /// <summary>
        /// The time (in seconds) between each frame of the animation<br/>
        /// (as opposed to updating per frame, which is dependant on FPS)
        /// </summary>
        protected float interval;
        /// <summary>
        /// Whether or not to repeat the animation when it finishes
        /// </summary>
        protected bool repeat;
        /// <summary>
        /// Controls the current frame of the animation
        /// </summary>
        protected int index = 0;
        /// <summary>
        /// The <see cref="SpriteRenderer"/> component used to display the current frame of the animation.
        /// </summary>
        protected SpriteRenderer? ownerSpriteRenderer;
        /// <summary>
        /// The <see cref="Timer"/> used to control the timing of the animation frames, based on the specified <see cref="interval"/> and <see cref="UseUnscaledTime"/> settings.
        /// </summary>
        protected Timer timer;

        /// <summary>
        /// The base class from which all type of animation should inherit<br/>
        /// This should be called by any subclass constructors<br/>
        /// The animation does not start automatically
        /// </summary>
        /// <param name="interval">The time (in seconds) between each frame of the animation</param>
        /// <param name="repeat">Whether or not to repeat the animation when it finishes</param>
        /// <param name="owner">The <see cref="GameObject"/> to be animated.</param>
        /// <param name="useUnscaledTime">Whether to use unscaled time for the animation, which is unaffected by <see cref="Time.TimeScale"/>.</param>
        protected Animator(float interval, bool repeat, GameObject owner, bool useUnscaledTime) : base(owner)
        {
            this.interval = interval;
            this.repeat = repeat;
            index = 0;
            Enabled = false; // Animations are not active by default
            UseUnscaledTime = useUnscaledTime;
            timer = new Timer(this.interval, UseUnscaledTime);
            timer.OnFinished += IncrementAnimation;
        }
        /// <summary>
        /// Called when the animator is attached to a <see cref="GameObject"/><br/>
        /// </summary>
        protected override void OnAttach()
        {
            ownerSpriteRenderer = Owner?.GetComponent<SpriteRenderer>();
            if (ownerSpriteRenderer == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) Animator requires SpriteRenderer. Disabling Animator");
                Enabled = false;
            }
        }

        /// <summary>
        /// Start the animation, or resume if it was paused.
        /// </summary>
        internal void Start()
        {
            if (Enabled)
                return; // already started
            Enabled = true;
            ActiveAnimations++;
            timer.Start();
            OnStart();
        }
        /// <summary>
        /// Called after <see cref="Start"/> finishes starting the animation, or resuming if it was paused/
        /// </summary>
        public virtual void OnStart() { }
        /// <summary>
        /// Reset the animation to the first frame, as if it had just started<br/>
        /// This does not stop the animation
        /// </summary>
        internal void Reset()
        {
            index = 0;
            timer.Start();
            OnReset();
        }
        /// <summary>
        /// Called after <see cref="Reset"/> finishes resetting the animation.
        /// </summary>
        public virtual void OnReset() { }
        /// <summary>
        /// Pauses the animation without resetting to the first frame<br/>
        /// Can be resumed using <see cref="Resume"/>
        /// </summary>
        internal void Pause()
        {
            Enabled = false;
            timer.Pause();
            ActiveAnimations--;
            OnPause();
        }
        /// <summary>
        /// Called after <see cref="Pause"/> finishes pausing the animation.
        /// </summary>
        public virtual void OnPause() { }

        /// <summary>
        /// Resumes the animation after being paused with the <see cref="Pause"/> method, without resetting to the first frame<br/>
        /// </summary>
        internal void Resume()
        {
            if (Enabled)
                return; // already running
            Enabled = true;
            timer.Resume();
            ActiveAnimations++;
            OnResume();
        }
        /// <summary>
        /// Called after <see cref="Resume"/> finishes resuming the animation.
        /// </summary>
        public virtual void OnResume() { }
        /// <summary>
        /// Stop the animation, remain on the current frame and reset to the start (without changing sprites)
        /// </summary>
        internal void Stop()
        {
            if (Enabled)
            {

                Enabled = false;
                ActiveAnimations--;
                Reset();
            }
            OnStop();
        }
        /// <summary>
        /// Called after <see cref="Stop"/> finishes stopping the animation.
        /// </summary>
        public virtual void OnStop() { }
        /// <summary>
        /// Destroy the animation<br/>
        /// It will never again be updated<br/>
        /// Do not attempt to use the animation after this has been called
        /// </summary>
        internal void Destroy()
        {
            if (Enabled)
                Stop();
            Owner?.Detach(this);
            OnDestroy();
        }
        /// <summary>
        /// Called after <see cref="Destroy"/> finishes destroying the animation.
        /// </summary>
        public virtual void OnDestroy() { }
        /// <summary>
        /// Increment the animation to the next keyframe<br/>
        /// This can be done in any way depending on the animation implementation
        /// </summary>
        public abstract void IncrementAnimation();
    }

    /// <summary>
    /// Animation type using an array of keyframes to define the animation
    /// </summary>
    public class KeyFrameAnimator : Animator
    {
        private readonly Texture2D[] keyFrames; // An array of frames defining the animation

        /// <summary>
        /// Animator type using an array of keyframes to define the animation
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to be animated. Must have a <see cref="SpriteRenderer"/> component</param>
        /// <param name="keyFrames">An array of frames defining the animation</param>
        /// <param name="interval">The time (in seconds) between each frame of the animation</param>
        /// <param name="repeat">Whether or not to repeat the animation when it finishes</param>
        /// <param name="useUnscaledTime">Whether to use unscaled time for the animation, which is unaffected by <see cref="Time.TimeScale"/>.</param>
        public KeyFrameAnimator(GameObject owner, Texture2D[] keyFrames, float interval, bool repeat, bool useUnscaledTime) : base(interval, repeat, owner, useUnscaledTime)
        {
            this.keyFrames = keyFrames;
        }

        /// <summary>
        /// Increment the animation to the next keyframe in the <see cref="keyFrames"/> array
        /// </summary>
        public override void IncrementAnimation()
        {
            if (ownerSpriteRenderer == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) KeyFrameAnimator missing SpriteRenderer. Cannot increment animation.");
                return;
            }
            index++;
            if (index >= keyFrames.Length) // no more frames left
            {
                if (repeat)
                {
                    index = 0; // reset to the first frame
                }
                else
                {
                    Stop();
                    return;
                }
            }
            timer.Start();
            ownerSpriteRenderer.ChangeSprite(keyFrames[index]);
        }
    }

    /// <summary>
    /// Animation type using an array of positions on a spritesheet to define the animation
    /// </summary>
    public class SpritesheetAnimator : Animator
    {
        private readonly Texture2D spritesheet; // The spritesheet to find the sprites from
        private readonly Vector2[] keyFramePositions; // The positions on the spritesheet of each frame of the animation

        /// <summary>
        /// Animation type using an array of positions on a spritesheet to define the animation 
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to be animated. Must have a <see cref="SpriteRenderer"/> component</param>
        /// <param name="spritesheet">The spritesheet to find the sprites from</param>
        /// <param name="keyFramePositions">The positions on the spritesheet of each frame of the animation</param>
        /// <param name="interval">The time (in seconds) between each frame of the animation</param>
        /// <param name="repeat">Whether or not to repeat the animation when it finishes</param>
        /// <param name="useUnscaledTime">Whether to use unscaled time for the animation, which is unaffected by <see cref="Time.TimeScale"/>.</param>
        public SpritesheetAnimator(GameObject owner, Texture2D spritesheet, Vector2[] keyFramePositions, float interval, bool repeat, bool useUnscaledTime) : base(interval, repeat, owner, useUnscaledTime)
        {
            this.spritesheet = spritesheet;
            this.keyFramePositions = keyFramePositions;
        }
        /// <summary>
        /// Start the animation, or resume if it was paused
        /// </summary>
        public override void OnStart()
        {
            if (ownerSpriteRenderer == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpritesheetAnimator missing SpriteRenderer. Cannot start animation.");
                return;
            }
            ownerSpriteRenderer.ChangeSprite(spritesheet);
        }
        /// <summary>
        /// Increment the animation to the next position in the <see cref="keyFramePositions"/> array
        /// </summary>
        public override void IncrementAnimation()
        {
            if (ownerSpriteRenderer == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpriteSheetAnimator missing SpriteRenderer. Cannot increment animation.");
                return;
            }
            index++;
            if (index >= keyFramePositions.Length) // no more frames left
            {
                if (repeat)
                {
                    Reset();
                }
                else
                {
                    Stop();
                    return;
                }
            }
            timer.Start();
            ownerSpriteRenderer.ChangeSpriteLocation(keyFramePositions[index]);
        }
    }
}
