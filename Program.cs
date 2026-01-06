using TCEngine;
using Raylib_cs;
using System;
using System.Numerics;
using TCEngine.Scenes;
using TCEngine.Testing;
static class Program
{
    // STAThread is required if you deploy using NativeAOT on Windows - See https://github.com/raylib-cs/raylib-cs/issues/301
    [STAThread]
    public static void Main()
    {
        Screen.CreateScreen("TCEngine - Raylib C# Game Engine", 1600, 900, 70, ConfigFlags.ResizableWindow, true);
        Debug.DrawGameObjectDebugInfo = true;

        Scene testGame = new ZeldaGame();
        SceneManager.Register(testGame, true);
        
        Game.Run();
    }
}