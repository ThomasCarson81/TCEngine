using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace TCEngine.Graphics
{
    /// <summary>
    /// Handles screen initialization, background drawing, resizing, and target FPS management.
    /// </summary>
    public static class Screen
    {
        private static Rectangle bgDestRect;
        private static Rectangle bgSourceRect;
        private static Texture2D? background;
        private static Color backgroundColor = Color.DarkGray;
        private static int targetFPS;

        /// <summary>
        /// The current screen width. <br/>
        /// Default width can be set before calling <see cref="CreateScreen"/>
        /// </summary>
        public static int Width { get; set; }
        /// <summary>
        /// The current screen height. <br/>
        /// Default height can be set before calling <see cref="CreateScreen"/>
        /// </summary>
        public static int Height { get; set; }
        /// <summary>
        /// The target frames per second. <br/>
        /// Default target FPS can be set before calling <see cref="CreateScreen"/>
        /// </summary>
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
        /// <summary>
        /// The <see cref="Texture2D"/> used as the screen background. <br/>
        /// If it is set, it will be drawn stretched to fit the screen dimensions. <br/>
        /// Otherwise, only <see cref="BackgroundColor"/> will be used.
        /// </summary>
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
        /// <summary>
        /// The color used to clear the screen background. <br/>
        /// </summary>
        public static Color BackgroundColor
        {
            get => backgroundColor;
            set => backgroundColor = value;
        }
        /// <summary>
        /// Creates and initializes the screen with the specified title, target FPS, and configuration flags.
        /// </summary>
        /// <param name="title">The name on the top of the window</param>
        /// <param name="targetFPS">Optional. The number of Frames Per Second to aim for.</param>
        /// <param name="configFlags">Optional. Any given <see cref="ConfigFlags"/> for the window.</param>
        /// <param name="initAudio">Optional. Whether to initialize the audio device.</param>
        /// <param name="width">The width of the screen. If not provided, <see cref="Width"/> is used.</param>
        /// <param name="height">The height of the screen. If not provided, <see cref="Height"/> is used.</param>
        public static void CreateScreen(string title, int? width = null, int? height = null, int? targetFPS = null, ConfigFlags? configFlags = null, bool initAudio = false)
        {
            if (width.HasValue)
                Width = width.Value;
            if (height.HasValue)
                Height = height.Value;
            if (configFlags.HasValue)
            {
                Raylib.SetConfigFlags(configFlags.Value);
            }
            Raylib.InitWindow(Width, Height, title);
            Console.Title = title;
            Image logo = Raylib.LoadImage("assets/branding/logo/LogoSmall.png");
            Raylib.SetWindowIcon(logo);
            Raylib.UnloadImage(logo);
            if (targetFPS.HasValue)
            {
                TargetFPS = targetFPS.Value;
            }
            if (initAudio)
            {
                Raylib.InitAudioDevice();
            }
            Debug.LogInfo($"Screen initialized. Width={Width} Height={Height} Title=\"{title}\" ConfigFlags={configFlags}");
        }
        /// <summary>
        /// Clears the screen with <see cref="BackgroundColor"/> and draws the <see cref="Background"/> if it is set.
        /// </summary>
        public static void DrawBackground()
        {
            Raylib.ClearBackground(BackgroundColor);
            bgDestRect = new(0, 0, Width, Height);
            if (background.HasValue)
                Raylib.DrawTexturePro(background.Value, bgSourceRect, bgDestRect, Vector2.Zero, 0, Color.White);
        }
        /// <summary>
        /// Checks if the window has been resized and updates <see cref="Width"/> and <see cref="Height"/> accordingly.
        /// </summary>
        public static void HandleResize()
        {
            if (Raylib.IsWindowResized())
            {
                Width = Raylib.GetScreenWidth();
                Height = Raylib.GetScreenHeight();
            }
        }
        /// <summary>
        /// Takes a screenshot and saves it to a file
        /// </summary>
        public static void TakeScreenshot()
        {
            string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // use current time for file name
            string filename = $"{time}.png";
            if (!Directory.Exists("screenshots")) // ensure screenshot directory exists
            {
                Directory.CreateDirectory("screenshots");
            }
            int tries = 1;
            while (File.Exists($"screenshots/{filename}")) // ensure file name is unique using "filename (x).png"
            {
                filename = $"{time} ({tries}).png";
                tries++;
            }
            try
            {
                // capture current window and move to screenshots directory
                Raylib.TakeScreenshot(filename);
                File.Move(filename, $"screenshots/{filename}");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to save screenshot: {filename} - {e.Message}");
            }
        }
    }
}
