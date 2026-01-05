using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace TCEngine.GameObjects
{
    /// <summary>
    /// Components are modular pieces of functionality that can be attached to <see cref="GameObject"/>s to give them specific behaviors or properties.<br/>
    /// Users can create custom components by inheriting from this class.<br/>
    /// </summary>
    public abstract class Component
    {
        public bool Enabled { get; set; } = true;
        public GameObject? Owner { get; private set; }
        /// <summary>
        /// A component that can be attached to a <see cref="GameObject"/><br/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to be attached to.</param>
        public Component(GameObject owner)
        {
            Attach(owner);
        }
        /// <summary>
        /// Attaches the component to <paramref name="owner"/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to attach this component to.</param>
        internal void Attach(GameObject owner)
        {
            Owner = owner;
            owner.Attach(this);
            OnAttach();
        }
        /// <summary>
        /// Detaches the component from <see cref="Owner"/>
        /// </summary>
        internal void Detach()
        {
            Owner?.Detach(this);
            Owner = null;
            OnDetach();
        }
        /// <summary>
        /// Called when the component is attached to <see cref="Owner"/><br/>
        /// </summary>
        protected virtual void OnAttach() { }
        /// <summary>
        /// Called when the component is detached from <see cref="Owner"/><br/>
        /// </summary>
        protected virtual void OnDetach() { }
    }
    /// <summary>
    /// Represents a component that can be updated
    /// </summary>
    public interface IUpdatableComponent
    {
        void Update();
    }
    /// <summary>
    /// Represents a component that can be drawn
    /// </summary>
    public interface IDrawableComponent
    {
        void Draw();
    }
    /// <summary>
    /// Represents a component that can have debug information drawn
    /// </summary>
    public interface IDebugDrawableComponent
    {
        void DrawDebug();
    }

    /// <summary>
    /// A Component that describes the position, rotation, and scale of a <see cref="GameObject"/><br/>
    /// </summary>
    public sealed class Transform : Component
    {
        public Vector2 Position { get; set; }
        public float Rotation { get; set; }
        public Vector2 Scale { get; set; }
        /// <summary>
        /// Describes the position, rotation, and scale of a <see cref="GameObject"/><br/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> being described</param>
        /// <param name="position">The position in world space of <paramref name="owner"/></param>
        /// <param name="rotation">The rotation in degrees of <paramref name="owner"/></param>
        /// <param name="scale">The scale of <paramref name="owner"/></param>
        public Transform(GameObject owner, Vector2? position = null, float rotation = 0.0f, Vector2? scale = null) : base(owner)
        {
            if (position == null)
            {
                Position = Vector2.Zero;
            }
            else
            {
                Position = position.Value;
            }
            Rotation = rotation;
            if (scale == null)
            {
                Scale = Vector2.One;
            }
            else
            {
                Scale = scale.Value;
            }

        }
    }
    /// <summary>
    /// A Component used to render a sprite for a <see cref="GameObject"/><br/>
    /// </summary>
    public sealed class SpriteRenderer : Component, IDrawableComponent
    {
        public Texture2D Texture;
        public Rectangle? SourceRect;
        public Color Tint = Color.White;
        public Vector2 Origin;
        public float Layer;
        //public bool FlipX = false; // Currently not implemented
        //public bool FlipY = false; // Currently not implemented

        private Transform? ownerTransform;
        /// <summary>
        /// The component used to render a sprite for a <see cref="GameObject"/><br/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to be rendered. Must have a <see cref="Transform"/> component.</param>
        /// <param name="texture">The sprite (or spritesheet) to use.</param>
        /// <param name="sourceRect">If <paramref name="texture"/> is a spritesheet, this determines the sprite location and size.</param>
        public SpriteRenderer(GameObject owner, Texture2D texture, Rectangle? sourceRect = null) : base(owner)
        {
            Texture = texture;
            SourceRect = sourceRect;
        }
        /// <summary>
        /// Called when the SpriteRenderer is attached to a GameObject<br/>
        /// </summary>
        protected override void OnAttach()
        {
            ownerTransform = Owner?.GetComponent<Transform>();
            if (ownerTransform == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpriteRenderer requires Transform. Disabling SpriteRenderer"); 
                Enabled = false;
            }
        }
        /// <summary>
        /// Used to change the sprite texture<br/>
        /// May be used to change the spritesheet being used
        /// </summary>
        /// <param name="newTexture"></param>
        public void ChangeSprite(Texture2D newTexture)
        {
            Texture = newTexture;
        }
        /// <summary>
        /// Used to change the location of the sprite within a spritesheet
        /// </summary>
        /// <param name="newSourceRectLocation">The location of the new sprite on the spritesheet</param>
        public void ChangeSpriteLocation(Vector2 newSourceRectLocation)
        {
            if (SourceRect == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpriteRenderer SourceRect is null. Cannot change sprite location.");
                return;
            }
            SourceRect = new Rectangle(
                newSourceRectLocation.X,
                newSourceRectLocation.Y,
                SourceRect.Value.Width,
                SourceRect.Value.Height
            );
        }
        /// <summary>
        /// Draws the sprite to the screen using the current transform, texture, and rendering settings.
        /// </summary>
        public void Draw()
        {
            if (ownerTransform == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpriteRenderer missing Transform. Cannot draw.");
                return;
            }
            float width = (SourceRect?.Width ?? Texture.Width) * ownerTransform.Scale.X;
            float height = (SourceRect?.Height ?? Texture.Height) * ownerTransform.Scale.Y;
            Raylib.DrawTexturePro(
                Texture,
                SourceRect ?? new Rectangle(0, 0, Texture.Width, Texture.Height), // Full texture if SourceRect is null
                new Rectangle(
                    ownerTransform.Position.X,
                    ownerTransform.Position.Y,
                    width,
                    height),
                Origin,
                ownerTransform.Rotation,
                Tint
            );
        }
    }
    /// <summary>
    /// The base class from which all type of animator component should inherit
    /// </summary>
    public abstract class Animator : Component, IUpdatableComponent
    {
        public static List<Animator> allAnimators = new(); // Used to update all animations in the main loop
        public static int ActiveAnimations { get; protected set; } = 0; // The number of currently active animations
        protected float lastUpdateTime; // used to measure how long since the last animation update
        protected float interval; // The time (in seconds) between each frame of the animation (as opposed to updating per frame, which is dependant on FPS)
        protected bool repeat; // Whether or not to repeat the animation when it finishes
        protected int index = 0; // Controls the current frame of the animation
        protected SpriteRenderer? ownerSpriteRenderer;

        /// <summary>
        /// The base class from which all type of animation should inherit<br/>
        /// This should be called by any subclass constructors<br/>
        /// The animation does not start automatically
        /// </summary>
        /// <param name="interval">The time (in seconds) between each frame of the animation</param>
        /// <param name="repeat">Whether or not to repeat the animation when it finishes</param>
        protected Animator(float interval, bool repeat, GameObject owner) : base(owner)
        {
            this.interval = interval;
            this.repeat = repeat;
            lastUpdateTime = (float)Raylib.GetTime();
            index = 0;
            allAnimators.Add(this);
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
            allAnimators.Remove(this);
            Owner?.Detach(this);
        }
        /// <summary>
        /// Update the animation, causing it to check if an increment is required<br/>
        /// Only updates if <see cref="Active"/> == true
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
