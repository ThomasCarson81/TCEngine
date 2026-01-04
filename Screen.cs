using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace TCEngine
{
    static class Screen
    {
        private static Rectangle bgDestRect;
        private static Rectangle bgSourceRect;
        private static Texture2D? background;
        private static Color backgroundColor = Color.DarkGray;
        private static int targetFPS;
        public static int Width { get; set; }
        public static int Height { get; set; }
        public static int TargetFPS
        {
            get => targetFPS;
            set
            {
                targetFPS = value;
                Raylib.SetTargetFPS(targetFPS);
                Debug.LogInfo($"Target FPS set to {targetFPS}");
            }
        }
        public static Texture2D? Background
        {
            get => background;
            set
            {
                background = value;
                if (background.HasValue)
                    bgSourceRect = new(0, 0, background.Value.Width, background.Value.Height);
            }
        }
        public static Color BackgroundColor
        {
            get => backgroundColor;
            set => backgroundColor = value;
        }
        public static void CreateScreen(string title, int? targetFPS = null, ConfigFlags? configFlags = null)
        {
            if (configFlags.HasValue)
            {
                Raylib.SetConfigFlags(configFlags.Value);
            }
            Raylib.InitWindow(Width, Height, title);
            if (targetFPS.HasValue)
            {
                TargetFPS = targetFPS.Value;
            }
            Debug.LogInfo($"Screen initialized. Width={Width} Height={Height} Title=\"{title}\" ConfigFlags={configFlags}");
        }
        public static void DrawBackground()
        {
            Raylib.ClearBackground(BackgroundColor);
            bgDestRect = new(0, 0, Width, Height);
            if (background.HasValue)
                Raylib.DrawTexturePro(background.Value, bgSourceRect, bgDestRect, Vector2.Zero, 0, Color.White);
        }
        public static void HandleResize()
        {
            if (Raylib.IsWindowResized())
            {
                Width = Raylib.GetScreenWidth();
                Height = Raylib.GetScreenHeight();
            }
        }
    }
}
