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

        private static string? lastLogMessage = null;
        private static int repeatedLogCount = 0;

        private static void Log(string type, string message, ConsoleColor color)
        {
            string messageToLog = $"[{type}] {message}";
            if (messageToLog == lastLogMessage)
            {
                repeatedLogCount++;
                Console.SetCursorPosition(0, Console.CursorTop - 1);
            }
            else
            {
                lastLogMessage = messageToLog;
                repeatedLogCount = 1;
            }
            Console.ForegroundColor = color;
            Console.WriteLine($"({repeatedLogCount}) [{type}] {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Logs an informational message to the console with a specific format.
        /// </summary>
        /// <param name="message">The info message to log</param>
        public static void LogInfo(string message)
        {
            Log("INFO", message, ConsoleColor.Cyan);
        }
        /// <summary>
        /// Logs a warning message to the console with a specific format.
        /// </summary>
        /// <param name="message">The warning message to log</param>
        public static void LogWarning(string message)
        {
            Log("WARNING", message, ConsoleColor.Yellow);
        }
        /// <summary>
        /// Logs an error message to the console with a specific format.
        /// </summary>
        /// <param name="message">The error message to log</param>
        public static void LogError(string message)
        {
            Log("ERROR", message, ConsoleColor.Red);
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
