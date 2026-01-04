using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine
{
    internal class Debug
    {
        public static void LogInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[INFO] {message}");
            Console.ResetColor();
        }
        public static void LogWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[WARNING] {message}");
            Console.ResetColor();
        }
        public static void LogError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }
        public static void LogSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[SUCCESS] {message}");
            Console.ResetColor();
        }
        public static void ShowFPS()
        {
            int fps = Raylib.GetFPS();
            Raylib.DrawText($"FPS: {fps}", Screen.Width - 120, 5, 20, Color.White);
        }
        public static void ShowCurrentAnimations()
        {
            int animations = Animation.allAnimations.Where(anim => anim.active).Count();
            Color color = (animations < 5) ? Color.Green : ((animations < 10) ? Color.Orange : Color.Red);
            Raylib.DrawText($"Active Animations: {animations}", 20, 20, 24, color);
        }
    }
}
