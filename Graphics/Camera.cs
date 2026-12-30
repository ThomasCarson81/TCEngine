using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using TCEngine.Timing;
using Timer = TCEngine.Timing.Timer;

namespace TCEngine.Graphics
{
    /// <summary>
    /// Handles 2D camera functionality, including position, zoom, rotation, and boundary constraints.
    /// </summary>
    public class Camera
    {
        private Camera2D camera2D;
        private Vector2 cameraCenter= new(0, 0);
        private Vector2 targetPosition;
        private int maxDistFromTarget;
        private Vector2 normalOffset;

        private static readonly Random randomShaker = new();

        /// <summary>
        /// Whether this <see cref="Camera"/> is currently shaking.
        /// </summary>
        public bool Shaking { get; set; } = false;
        private float shakeIntensity = 0;
        private Timer? shakeTimer;
        
        /// <summary>
        /// The lowest X position this <see cref="Camera"/> is permitted to occupy.
        /// </summary>
        public static int MinXBounds { get; set; } = 0;
        /// <summary>
        /// The largest X position this <see cref="Camera"/> is permitted to occupy.
        /// </summary>
        public static int MaxXBounds { get; set; } = 3000;
        /// <summary>
        /// The lowest Y position this <see cref="Camera"/> is permitted to occupy.
        /// </summary>
        public static int MinYBounds { get; set; } = 0;
        /// <summary>
        /// The largest Y position this <see cref="Camera"/> is permitted to occupy.
        /// </summary>
        public static int MaxYBounds { get; set; } = 3000;

        /// <summary>
        /// The <see cref="Camera"/> currently in use by the screen.<br/>
        /// This is not set by default, please set this to your active camera for the engine to draw certain components properly.
        /// </summary>
        public static Camera? Active { get; set; } = null;

        /// <summary>
        /// The maximum distance the camera can be from the target position before it starts to move towards it.
        /// </summary>
        public int MaxDistFromTarget
        {
            get => maxDistFromTarget;
            set => maxDistFromTarget = value;
        }
        /// <summary>
        /// The position that the camera is targeting to follow.
        /// </summary>
        public Vector2 TargetPosition
        {
            get => targetPosition;
            set => targetPosition = value;
        }
        /// <summary>
        /// The zoom level of this <see cref="Camera"/>.
        /// </summary>
        public float Zoom
        {
            get => camera2D.Zoom;
            set => camera2D.Zoom = value;
        }

        /// <summary>
        /// Converts from Screen Coordinates to World-Space Coordinates
        /// </summary>
        /// <param name="screenPosition">The position on the screen to use</param>
        /// <returns>The corresponding position in World-Space</returns>
        public Vector2 ScreenToWorldSpace(Vector2 screenPosition)
        {
            return Raylib.GetScreenToWorld2D(screenPosition, camera2D);
        }
        /// <summary>
        /// Converts from World-Space to Screen Coordinates Coordinates
        /// </summary>
        /// <param name="worldPosition">The position on the screen to use</param>
        /// <returns>The corresponding position in Screen Space</returns>
        public Vector2 WorldToScreenSpace(Vector2 worldPosition)
        {
            return Raylib.GetWorldToScreen2D(worldPosition, camera2D);
        }
        /// <summary>
        /// Creates a new Camera instance with specified parameters.
        /// </summary>
        /// <param name="offset">The constant offset added to camera position</param>
        /// <param name="target">The initial camera target position</param>
        /// <param name="rotation">The rotation in degrees of the camera. Defaults to 0.0f</param>
        /// <param name="zoom">The camera zoom. Defaults to 1.0f</param>
        /// <param name="maxDistFromTarget"></param>
        public Camera(Vector2? offset = null, Vector2? target = null, float rotation = 0.0f, float zoom = 1.0f, int maxDistFromTarget = 0)
        {
            camera2D = new Camera2D()
            {
                Offset = offset ?? new Vector2(Screen.Width / 2f, Screen.Height / 2f),
                Target = target ?? new Vector2(0, 0),
                Rotation = rotation,
                Zoom = zoom
            };
            this.maxDistFromTarget = maxDistFromTarget;
        }
        /// <summary>
        /// Sets the camera movement bounds.<br/>
        /// The camera will not move beyond these bounds when following the target.
        /// </summary>
        /// <param name="minX">The furthest left the camera may move</param>
        /// <param name="minY">The furthest up the camera may move</param>
        /// <param name="maxX">The furthest right the camera may move</param>
        /// <param name="maxY">The furthest down the camera may move</param>
        public static void SetBounds(int minX, int minY, int maxX, int maxY)
        {
            MinXBounds = minX;
            MinYBounds = minY;
            MaxXBounds = maxX;
            MaxYBounds = maxY;
        }
        /// <summary>
        /// Begins 2D mode for rendering with this camera.
        /// </summary>
        public void BeginMode()
        {
            Raylib.BeginMode2D(camera2D);
        }
        /// <summary>
        /// Ends 2D mode for rendering with this camera.
        /// </summary>
        public static void EndMode()
        {
            Raylib.EndMode2D();
        }
        /// <summary>
        /// Starts a camera shake.<br/>
        /// Uses camera offset for shaking.
        /// </summary>
        /// <param name="intensity">The intensity of the camera shake.</param>
        /// <param name="duration">The duration in seconds for the shake.</param>
        /// <param name="infinite">Shake infinitely, ignoring <paramref name="duration"/>. <see cref="StopShake()"/> must be called to stop the shaking.</param>
        /// <param name="useUnscaledTime">Whether to use unscaled time for the shake duration. If true, the shake will last for the specified duration in real time, regardless of <see cref="Time.TimeScale"/>.</param>
        public void Shake(float intensity=1.0f, float duration=1.0f, bool infinite=false, bool useUnscaledTime=false)
        {
            if (Shaking)
            {
                Debug.LogWarning("Cannot start shake while already shaking.");
                return;
            }
            normalOffset = camera2D.Offset;
            Shaking = true;
            shakeIntensity = intensity;
            if (!infinite) // if not shaking infinitely, set up timer to stop shake after duration
            {
                shakeTimer?.Dispose();
                shakeTimer = new Timer(duration, useUnscaledTime);
                shakeTimer.OnFinished += StopShake;
                shakeTimer.Start();
            }
        }
        /// <summary>
        /// Forcefully ends the camera shake
        /// </summary>
        public void StopShake()
        {
            if (!Shaking)
                return;
            Shaking = false;
            camera2D.Offset = normalOffset;
        }
        /// <summary>
        /// Updates the camera shake<br/>
        /// </summary>
        private void ShakeUpdate()
        {
            float xShake = shakeIntensity * (float)(-1 + 2 * randomShaker.NextDouble());
            float yShake = shakeIntensity * (float)(-1 + 2 * randomShaker.NextDouble());
            camera2D.Offset = normalOffset;
            camera2D.Offset += new Vector2(xShake, yShake);
        }
        /// <summary>
        /// Updates the camera position based on the target position and maximum distance allowed from the target.
        /// </summary>
        /// <param name="newTarget">An updated target position, if required</param>
        public void Update(Vector2? newTarget = null)
        {
            if (newTarget.HasValue)
            {
                TargetPosition = newTarget.Value;
            }
            if (Math.Abs(cameraCenter.X - targetPosition.X) > maxDistFromTarget) // if camera is too far from target on X axis
            {
                cameraCenter.X = targetPosition.X + Math.Sign(cameraCenter.X - targetPosition.X) * maxDistFromTarget; // set it MaxDist away from target in same direction

                int halfScreenWidth = Screen.Width / 2; 
                cameraCenter.X = Raymath.Clamp(cameraCenter.X, MinXBounds + halfScreenWidth, MaxXBounds - halfScreenWidth);
            }
            if (Math.Abs(cameraCenter.Y - targetPosition.Y) > maxDistFromTarget) // if camera is too far from target on Y axis
            {
                cameraCenter.Y = targetPosition.Y + Math.Sign(cameraCenter.Y - targetPosition.Y) * maxDistFromTarget; // set it MaxDist away from target in same direction

                int halfScreenHeight = Screen.Height / 2;
                cameraCenter.Y = Raymath.Clamp(cameraCenter.Y, MinYBounds + halfScreenHeight, MaxYBounds - halfScreenHeight);
            }
            // Ensure to set camera target AFTER target position has been updated to prevent unwanted target movement on screen
            camera2D.Target = cameraCenter; 
            if (Shaking)
            {
                ShakeUpdate();
            }
        }
    }
}
