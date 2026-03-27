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
    }
}
