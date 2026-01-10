using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine;
using TCEngine.Scenes;
using TCEngine.Input;

namespace TCEngine.Testing
{
    internal class ZeldaGame : Scene
    {
        public static Texture2D grass;

        static readonly KeyBind toggleFPSTarget = new()
        {
            Binds = [KeyboardKey.I],
            Mode = MultiBindMode.Any
        };
        static readonly MouseBind zoomIn = new()
        {
            Binds = [MouseButton.Extra],
            Mode = MultiBindMode.Any
        };
        static readonly MouseBind zoomOut = new()
        {
            Binds = [MouseButton.Side],
            Mode = MultiBindMode.Any
        };
        private static Player? player;

        public override void OnEnter()
        {
            Screen.BackgroundColor = Color.DarkGray;
            Screen.Background = Raylib.LoadTexture("ERN BG.png");
            grass = Raylib.LoadTexture("grass.png");
            Camera.SetBounds(0, 0, 6000, 6000);
            player = new(Player.idle, new Vector2(1000, 1000), this, drawDebug: true);
        }

        public override void OnDrawBackground()
        {
            MainCamera.BeginMode();
            DrawWorld();
            Camera.EndMode();
        }
        public static void DrawWorld()
        {
            for (int i = 0; i < grass.Width * 100; i += grass.Width)
            {
                for (int j = 0; j < grass.Width * 100; j += grass.Width)
                {
                    Raylib.DrawTexture(grass, i, j, Color.White);
                }
            }
        }
        public override void OnUpdate()
        {
            if (player != null)
                MainCamera.TargetPosition = player.transform.Position;
            HandleDebugBinds();
        }
        void HandleDebugBinds()
        {
            if (toggleFPSTarget.IsPressed())
            {
                if (Screen.TargetFPS == 70)
                {
                    Screen.TargetFPS = 30;
                }
                else
                {
                    Screen.TargetFPS = 70;
                }
            }
            if (zoomIn.IsPressed())
            {
                MainCamera.Zoom += 0.1f;
            }
            if (zoomOut.IsPressed())
            {
                MainCamera.Zoom -= 0.1f;
            }
            MainCamera.Zoom = Raymath.Clamp(MainCamera.Zoom, 0.01f, 3.0f);
        }
    }
}
