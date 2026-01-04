using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace TCEngine
{
    internal class Camera
    {
        private Camera2D camera2D;
        private Vector2 cameraCenter= new Vector2(0, 0);
        private Vector2 targetPosition;
        private int maxDistFromTarget;
        public static int minXBounds = 0;
        public static int maxXBounds = 3000;
        public static int minYBounds = 0;
        public static int maxYBounds = 3000;

        public int MaxDistFromTarget
        {
            get => maxDistFromTarget;
            set => maxDistFromTarget = value;
        }
        public Vector2 TargetPosition
        {
            get => targetPosition;
            set => targetPosition = value;
        }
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
        public void SetBounds(int minX, int minY, int maxX, int maxY)
        {
            minXBounds = minX;
            minYBounds = minY;
            maxXBounds = maxX;
            maxYBounds = maxY;
        }
        public void BeginMode()
        {
            Raylib.BeginMode2D(camera2D);
        }
        public void EndMode()
        {
            Raylib.EndMode2D();
        }
        public void Update(Vector2? newTarget = null)
        {
            if (newTarget.HasValue)
            {
                targetPosition = newTarget.Value;
            }
            if (Math.Abs(cameraCenter.X - targetPosition.X) > maxDistFromTarget)
            {
                cameraCenter.X = targetPosition.X + Math.Sign(cameraCenter.X - targetPosition.X) * maxDistFromTarget;
                if ((cameraCenter.X - Screen.Width / 2) < minXBounds)
                {
                    cameraCenter.X = minXBounds + Screen.Width / 2;
                }
                if ((cameraCenter.X + Screen.Width / 2) > maxXBounds)
                {
                    cameraCenter.X = maxXBounds - Screen.Width / 2;
                }
            }
            if (Math.Abs(cameraCenter.Y - targetPosition.Y) > maxDistFromTarget)
            {
                cameraCenter.Y = targetPosition.Y + Math.Sign(cameraCenter.Y - targetPosition.Y) * maxDistFromTarget;
                if ((cameraCenter.Y - Screen.Height / 2) < minYBounds)
                {
                    cameraCenter.Y = minYBounds + Screen.Height / 2;
                }
                if ((cameraCenter.Y + Screen.Height / 2 ) > maxYBounds)
                {
                    cameraCenter.Y = maxXBounds - Screen.Height / 2;
                }
            }
            // Camera follows player
            // Ensure to set camera target AFTER player position has been updated to prevent unwanted player movement on screen
            camera2D.Target = cameraCenter; // UNCOMMENT TO MAKE CAMERA FOLLOW PLAYER
        }
    }
}
