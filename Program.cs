using TCEngine;
using Raylib_cs;
using System;
using System.Numerics;
static class Program
{
    public static Texture2D grass;

    static TCEngine.Input.KeyBind toggleFPSTarget = new()
    {
        Binds = [KeyboardKey.I],
        Mode = TCEngine.Input.MultiKeyBindMode.Any
    };
    static Player player = new Player(Player.idle, new Vector2(1000, 1000));
    static Camera camera = new Camera();
    // STAThread is required if you deploy using NativeAOT on Windows - See https://github.com/raylib-cs/raylib-cs/issues/301
    [STAThread]
    public static void Main()
    {
        //Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Screen.Width = 1600;
        Screen.Height = 900;
        Screen.CreateScreen("TCEngine - Raylib C# Game Engine", 70, ConfigFlags.ResizableWindow);
        Screen.BackgroundColor = Color.DarkGray;
        //Screen.Background = Raylib.LoadTexture("ERN BG.png");
        Player.LoadTextures();
        grass = Raylib.LoadTexture("grass.png");
        while (!Raylib.WindowShouldClose())
        {
            MainLoop();
        }
        Raylib.CloseWindow();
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
        Program.player.Draw();
    }
    static void MainLoop()
    {
        player.Update();
        camera.Update(player.rect.Position);
        Animation.UpdateAllAnimations();
        Screen.HandleResize();
        Draw();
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
    }
    static void Draw()
    {
        Raylib.BeginDrawing();
        Screen.DrawBackground();

        #region Screen Space
        Debug.ShowFPS();
        Debug.ShowCurrentAnimations();
        #endregion

        #region World Space
        camera.BeginMode();
        DrawWorld();
        player.Draw();
        camera.EndMode();
        #endregion
        Raylib.EndDrawing();
    }
}