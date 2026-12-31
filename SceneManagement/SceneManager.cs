using Raylib_cs;
using TCEngine.Graphics;

namespace TCEngine.SceneManagement
{
    /// <summary>
    /// Manages scene registration, switching, updating, and drawing.
    /// </summary>
    public sealed class SceneManager
    {
        private static readonly Dictionary<string, Scene> scenes = [];
        private static Scene? currentScene;
        private static Scene? nextScene;

        /// <summary>
        /// Gets the currently active scene.
        /// </summary>
        /// <returns>The currently active scene, or null if no scene is active.</returns>
        public static Scene? GetCurrentScene()
        {
            return currentScene;
        }
        /// <summary>
        /// Registers a new scene with the SceneManager.
        /// </summary>
        /// <param name="scene">The scene to be registered.</param>
        /// <param name="requestChange">Immediately request a scene change to the scene once registered</param>
        public static void Register(Scene scene, bool requestChange=false)
        {
            scenes[scene.Name] = scene;
            scene.Create();
            if (requestChange)
                RequestChange(scene.Name);
        }
        /// <summary>
        /// Queues a scene change on the next update cycle to the scene with the specified name.<br/>
        /// If no scene with the given name exists, an error is logged and the scene is not changed.
        /// </summary>
        /// <param name="name">The name of the scene to change to.</param>
        public static void RequestChange(string name)
        {
            if (scenes.TryGetValue(name, out var scene))
                nextScene = scene;
            else
                Debug.LogError($"Scene '{name}' not found");
        }
        /// <summary>
        /// Transitions to the next scene, calling OnExit on the current scene and OnEnter on the new scene.
        /// </summary>
        private static void SwitchScene()
        {
            currentScene?.Exit();
            currentScene = nextScene;
            nextScene = null;
            currentScene?.Enter();
        }
        /// <summary>
        /// Updates the current scene. If a scene change has been requested, it switches to the new scene first.<br/>
        /// </summary>
        public static void Update()
        {
            if (nextScene != null)
                SwitchScene();
            currentScene?.Update();
            currentScene?.UpdateUI();
            Screen.HandleResize();
        }
        /// <summary>
        /// Called between frames.<br/>
        /// Updates all interval updatable objects and components in the scene. 
        /// </summary>
        public static void IntervalUpdate()
        {
            currentScene?.IntervalUpdate();
        }
        /// <summary>
        /// Draws the current scene, including background, main content, UI, and debug information.<br/>
        /// SceneManager does NOT handle cameras and world/screen space - this must be handled within the scene's draw methods.
        /// </summary>
        public static void Draw()
        {
            Raylib.BeginDrawing();
            currentScene?.DrawBackground();
            currentScene?.Draw();
            currentScene?.DrawUI();
            currentScene?.DrawDebug();
            Raylib.EndDrawing();
        }

        internal static void UpdateSoundPitches()
        {
            Debug.LogInfo("SceneManager.cs UpdateSoundPitches()");
            currentScene?.UpdateSoundPitches();
        }
    }
    
}
