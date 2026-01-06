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

        static KeyBind toggleFPSTarget = new()
        {
            Binds = [KeyboardKey.I],
            Mode = MultiBindMode.Any
        };
        static MouseBind zoomIn = new()
        {
            Binds = [MouseButton.Extra],
            Mode = MultiBindMode.Any
        };
        static MouseBind zoomOut = new()
        {
            Binds = [MouseButton.Side],
            Mode = MultiBindMode.Any
        };
        private static Player? player;
        static readonly Camera camera = new();


        public override void OnEnter()
        {
            Screen.BackgroundColor = Color.DarkGray;
            Screen.Background = Raylib.LoadTexture("ERN BG.png");
            grass = Raylib.LoadTexture("grass.png");
            Camera.SetBounds(0, 0, 6000, 6000);
            Camera.Active = camera;
            player = new(Player.idle, new Vector2(1000, 1000), this, drawDebug: true);
        }

        public override void DrawBackground()
        {
            Screen.DrawBackground();
        }
        public override void Draw()
        {
            camera.BeginMode();
            DrawWorld();
            base.Draw();
            camera.EndMode();
        }
        public override void DrawDebug()
        {
            base.DrawDebug();
            Debug.ShowFPS();
            Debug.ShowCurrentAnimations();
        }
        public void DrawWorld()
        {
            for (int i = 0; i < grass.Width * 100; i += grass.Width)
            {
                for (int j = 0; j < grass.Width * 100; j += grass.Width)
                {
                    Raylib.DrawTexture(grass, i, j, Color.White);
                }
            }
        }
        public override void Update()
        {
            base.Update();
            camera.Update(player?.transform.Position);
            HandleDebugBinds();
        }
        static void HandleDebugBinds()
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
                camera.Zoom += 0.1f;
            }
            if (zoomOut.IsPressed())
            {
                camera.Zoom -= 0.1f;
            }
            camera.Zoom = Raymath.Clamp(camera.Zoom, 0.01f, 3.0f);
        }
    }
}
