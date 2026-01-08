using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.GameObjects;

namespace TCEngine.Components
{
    /// <summary>
    /// The base class from which all type of animator component should inherit
    /// </summary>
    public abstract class Animator : Component, IUpdatableComponent
    {
        //public static List<Animator> allAnimators = new(); // Used to update all animations in the main loop
        /// <summary>
        /// The number of currently active animations in the game.
        /// </summary>
        public static int ActiveAnimations { get; protected set; } = 0;
        /// <summary>
        /// Used to measure how long it has been since the last animation update
        /// </summary>
        protected float lastUpdateTime;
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
        /// The base class from which all type of animation should inherit<br/>
        /// This should be called by any subclass constructors<br/>
        /// The animation does not start automatically
        /// </summary>
        /// <param name="interval">The time (in seconds) between each frame of the animation</param>
        /// <param name="repeat">Whether or not to repeat the animation when it finishes</param>
        /// <param name="owner">The <see cref="GameObject"/> to be animated.</param>
        protected Animator(float interval, bool repeat, GameObject owner) : base(owner)
        {
            this.interval = interval;
            this.repeat = repeat;
            lastUpdateTime = (float)Raylib.GetTime();
            index = 0;
            //allAnimators.Add(this);
            Enabled = false; // Animations are not active by default
        }
        /// <summary>
        /// Called when the animator is attached to a GameObject<br/>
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
        /// Start the animation, or resume if it was paused
        /// </summary>
        public virtual void Start()
        {
            Enabled = true;
            ActiveAnimations++;
            lastUpdateTime = (float)Raylib.GetTime();
            IncrementAnimation();
        }
        /// <summary>
        /// Reset the animation to the first frame, as if it had just started<br/>
        /// This does not stop the animation
        /// </summary>
        public virtual void Reset()
        {
            index = 0;
            lastUpdateTime = (float)Raylib.GetTime();
        }
        /// <summary>
        /// Pauses the animation without resetting to the first frame<br/>
        /// Can be resumed using <see cref="Start"/>
        /// </summary>
        public virtual void Pause()
        {
            Enabled = false;
            ActiveAnimations--;
        }
        /// <summary>
        /// Stop the animation, remain on the current frame and reset to the start (without changing sprites)
        /// </summary>
        public virtual void Stop()
        {
            if (!Enabled)
                return;
            Enabled = false;
            ActiveAnimations--;
            Reset();
        }
        /// <summary>
        /// Destroy the animation<br/>
        /// It will never again be updated<br/>
        /// Do not attempt to use the animation after this has been called
        /// </summary>
        public virtual void Kill()
        {
            if (Enabled)
                Stop();
            //allAnimators.Remove(this);
            Owner?.Detach(this);
        }
        /// <summary>
        /// Update the animation, causing it to check if an increment is required<br/>
        /// Only updates if <see cref="Component.Enabled"/> == true
        /// </summary>
        public virtual void Update()
        {
            if (!Enabled)
            {
                return;
            }
            if (Raylib.GetTime() >= lastUpdateTime + interval)
            {
                IncrementAnimation();
            }
        }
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
        public KeyFrameAnimator(GameObject owner, Texture2D[] keyFrames, float interval, bool repeat) : base(interval, repeat, owner)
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
            lastUpdateTime = (float)Raylib.GetTime();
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
        public SpritesheetAnimator(GameObject owner, Texture2D spritesheet, Vector2[] keyFramePositions, float interval, bool repeat) : base(interval, repeat, owner)
        {
            this.spritesheet = spritesheet;
            this.keyFramePositions = keyFramePositions;
        }
        /// <summary>
        /// Start the animation, or resume if it was paused
        /// </summary>
        public override void Start()
        {
            if (ownerSpriteRenderer == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpritesheetAnimator missing SpriteRenderer. Cannot start animation.");
                return;
            }
            ownerSpriteRenderer.ChangeSprite(spritesheet);
            base.Start();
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
            lastUpdateTime = (float)Raylib.GetTime();
            ownerSpriteRenderer.ChangeSpriteLocation(keyFramePositions[index]);
        }
    }
}
