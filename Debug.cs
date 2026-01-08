using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.Components;
using TCEngine.GameObjects;

namespace TCEngine
{
    /// <summary>
    /// Utility class for logging debug information and displaying performance metrics.
    /// </summary>
    public static class Debug
    {
        /// <summary>
        /// Draw debug information relating to <see cref="GameObject"/>s to the screen.
        /// </summary>
        public static bool DrawGameObjectDebugInfo { get; set; } = false;
        //static UI.Label labelFPS = new("FPS: --", (Screen.Width - 120), 5, 100, 50, 20, Color.White, true);
        //static UI.Label labelAnimations = new("Active Animations: --", 70, 5, 100, 50, 20, Color.White, true);
        /// <summary>
        /// Logs an informational message to the console with a specific format.
        /// </summary>
        /// <param name="message">The info message to log</param>
        public static void LogInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[INFO] {message}");
            Console.ResetColor();
        }
        /// <summary>
        /// Logs a warning message to the console with a specific format.
        /// </summary>
        /// <param name="message">The warning message to log</param>
        public static void LogWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[WARNING] {message}");
            Console.ResetColor();
        }
        /// <summary>
        /// Logs an error message to the console with a specific format.
        /// </summary>
        /// <param name="message">The error message to log</param>
        public static void LogError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }
        /// <summary>
        /// Logs a success message to the console with a specific format.
        /// </summary>
        /// <param name="message">The success message to log</param>
        public static void LogSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[SUCCESS] {message}");
            Console.ResetColor();
        }
        ///// <summary>
        ///// Displays the current frames per second (FPS) on the screen.<br/>
        ///// Should be called within the main drawing loop.<br/>
        ///// Rendered at the top-right corner of the screen.
        ///// </summary>
        //public static void ShowFPS()
        //{
        //    int fps = Raylib.GetFPS();
        //    labelFPS.text = $"FPS: {fps}";
        //    labelFPS.Draw();
        //}
        ///// <summary>
        ///// Displays the number of active animations on the screen.<br/>
        ///// Should be called within the main drawing loop.<br/>
        ///// Rendered at the top-left corner of the screen.<br/>
        ///// </summary>
        //public static void ShowCurrentAnimations()
        //{
        //    Color color = (Animator.ActiveAnimations < 5) ? Color.Green : ((Animator.ActiveAnimations < 10) ? Color.Orange : Color.Red);
        //    labelAnimations.color = color;
        //    labelAnimations.text = $"Active Animations: {Animator.ActiveAnimations}";
        //    labelAnimations.Draw();
        //}
    }
}
