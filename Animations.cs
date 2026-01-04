using System;
using System.Numerics;
using Raylib_cs;

namespace TCEngine;

/// <summary>
/// The base class from which all type of animation should inherit
/// </summary>
public abstract class Animation
{
    public static List<Animation> allAnimations = new(); // Used to update all animations in the main loop

    protected float lastUpdateTime; // used to measure how long since the last animation update
    protected float interval; // The time (in seconds) between each frame of the animation (as opposed to updating per frame, which is dependant on FPS)
    protected bool repeat; // Whether or not to repeat the animation when it finishes
    protected int index = 0; // Controls the current frame of the animation
    public bool active = false;

    /// <summary>
    /// The base class from which all type of animation should inherit<br/>
    /// This should be called by any subclass constructors<br/>
    /// The animation does not start automatically
    /// </summary>
    /// <param name="interval">The time (in seconds) between each frame of the animation</param>
    /// <param name="repeat">Whether or not to repeat the animation when it finishes</param>
    protected Animation(float interval, bool repeat)
    {
        this.interval = interval;
        this.repeat = repeat;
        lastUpdateTime = (float)Raylib.GetTime();
        index = 0;
        allAnimations.Add(this);
    }

    /// <summary>
    /// Start the animation, or resume if it was paused
    /// </summary>
    public void Start()
    {
        active = true;
        lastUpdateTime = (float)Raylib.GetTime();
        IncrementAnimation();
    }
    /// <summary>
    /// Reset the animation to the first frame, as if it had just started<br/>
    /// This does not stop the animation
    /// </summary>
    public void Reset()
    {
        index = 0;
        lastUpdateTime = (float)Raylib.GetTime();
    }
    /// <summary>
    /// Pauses the animation without resetting to the first frame<br/>
    /// Can be resumed using <see cref="Start"/>
    /// </summary>
    public void Pause()
    {
        active = false;
    }
    /// <summary>
    /// Stop the animation, remain on the current frame and reset to the start (without changing sprites)
    /// </summary>
    public void Stop()
    {
        active = false;
        Reset();
    }
    /// <summary>
    /// Destroy the animation<br/>
    /// It will never again be updated<br/>
    /// Do not attempt to use the animation after this has been called
    /// </summary>
    public void Kill()
    {
        allAnimations.Remove(this);
    }
    
    /// <summary>
    /// Update the animation, causing it to check if an increment is required<br/>
    /// Only updates if <see cref="active"/> == true
    /// </summary>
    public void Update()
    {
        if (!active)
        {
            return;
        }
        if (Raylib.GetTime() >= lastUpdateTime + interval)
        {
            IncrementAnimation();
        }
    }

    /// <summary>
    /// Update all currently instantiated animations
    /// </summary>
    public static void UpdateAllAnimations()
    {
        foreach (Animation animation in allAnimations)
        {
            animation.Update();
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
public class KeyFrameAnimation : Animation
{
    private readonly IKeyFrameAnimated obj; // The object to be animated
    private readonly Texture2D[] keyFrames; // An array of frames defining the animation
    /// <summary>
    /// Animation type using an array of keyframes to define the animation
    /// </summary>
    /// <param name="obj">The object to be animated. Must implement <see cref="IKeyFrameAnimated"/></param>
    /// <param name="keyFrames">An array of frames defining the animation</param>
    /// <param name="interval">The time (in seconds) between each frame of the animation</param>
    /// <param name="repeat">Whether or not to repeat the animation when it finishes</param>
    public KeyFrameAnimation(IKeyFrameAnimated obj, Texture2D[] keyFrames, float interval, bool repeat) : base(interval, repeat)
    {
        this.obj = obj;
        this.keyFrames = keyFrames;
    }

    /// <summary>
    /// Increment the animation to the next keyframe in the <see cref="keyFrames"/> array
    /// </summary>
    public override void IncrementAnimation()
    {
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
        obj.ChangeSprite(keyFrames[index]);
    }
}

/// <summary>
/// Animation type using an array of positions on a spritesheet to define the animation
/// </summary>
public class SpritesheetAnimation : Animation
{
    private readonly ISpritesheetAnimated obj; // The object to be animated
    private readonly Texture2D spritesheet; // The spritesheet to find the sprites from
    private readonly Vector2[] keyFramePositions; // The positions on the spritesheet of each frame of the animation

    /// <summary>
    /// Animation type using an array of positions on a spritesheet to define the animation 
    /// </summary>
    /// <param name="obj">The object to be animated. Must implement <see cref="ISpritesheetAnimated"/></param>
    /// <param name="spritesheet">The spritesheet to find the sprites from</param>
    /// <param name="keyFramePositions">The positions on the spritesheet of each frame of the animation</param>
    /// <param name="interval">The time (in seconds) between each frame of the animation</param>
    /// <param name="repeat">Whether or not to repeat the animation when it finishes</param>
    public SpritesheetAnimation(ISpritesheetAnimated obj, Texture2D spritesheet, Vector2[] keyFramePositions, float interval, bool repeat) : base(interval, repeat)
    {
        this.obj = obj;
        this.keyFramePositions = keyFramePositions;
        this.spritesheet = spritesheet;
    }
    
    /// <summary>
    /// Increment the animation to the next position in the <see cref="keyFramePositions"/> array
    /// </summary>
    public override void IncrementAnimation()
    {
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
        obj.ChangeSprite(spritesheet, keyFramePositions[index]);
    }
}

/// <summary>
/// An object which can be animated using the <see cref="KeyFrameAnimation"/> class
/// </summary>
public interface IKeyFrameAnimated
{
    /// <summary>
    /// Updates the object's sprite to the given <paramref name="sprite"/>
    /// </summary>
    /// <param name="sprite">The new sprite to display</param>
    public void ChangeSprite(Texture2D sprite);
}

/// <summary>
/// An object which can be animated using the <see cref="SpritesheetAnimation"/> class
/// </summary>
public interface ISpritesheetAnimated
{
    /// <summary>
    /// Updates the object's sprite to the one found at <paramref name="spritePosition"/>
    /// on the <paramref name="spritesheet"/>
    /// </summary>
    /// <param name="spritesheet">The spritesheet of the animation<br/>This should be handled here so as to support multiple animations on the same object</param>
    /// <param name="spritePosition">The position of the desired sprite on the <paramref name="spritesheet"/></param>
    public void ChangeSprite(Texture2D spritesheet, Vector2 spritePosition);
}
