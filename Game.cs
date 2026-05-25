using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.SceneManagement;
using TCEngine.Timing;
using TCEngine.Resources;
using Timer = TCEngine.Timing.Timer;

namespace TCEngine
{
    /// <summary>
    /// A class for handling the main game loop and shutdown.
    /// </summary>
    public static class Game
    {
        /// <summary>
        /// Run the main game loop, and dispose of currently used resources once finished.
        /// </summary>
        public static void Run()
        {
            Raylib.SetTextLineSpacing(1); // weird multiline magic
            while (!Raylib.WindowShouldClose())
            {
                SceneManager.IntervalUpdate();
                Time.Update();
                Timer.UpdateAll();
                SceneManager.Update();
                SceneManager.Draw();
            }
            Raylib.CloseWindow();
            if (Raylib.IsAudioDeviceReady())
                Raylib.CloseAudioDevice();
            UnloadAllResources();
        }

        /// <summary>
        /// Unloads all resources managed by the engine, such as textures and sounds.
        /// </summary>
        public static void UnloadAllResources()
        {
            Textures.UnloadAll();
            Sounds.UnloadAll();
            Fonts.UnloadAll();
        }
    }
}
