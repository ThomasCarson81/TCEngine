using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.Scenes;

namespace TCEngine
{
    /// <summary>
    /// A class for handling the main game loop and shutdown.
    /// </summary>
    public static class Game
    {
        public static void Run()
        {
            while (!Raylib.WindowShouldClose())
            {
                SceneManager.Update();
                SceneManager.Draw();
            }
            Raylib.CloseWindow();
            if (Raylib.IsAudioDeviceReady())
                Raylib.CloseAudioDevice();
        }
    }
}
