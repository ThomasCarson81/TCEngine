using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.GameObjects;
using TCEngine.UI;

namespace TCEngine.Scenes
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
            scene.OnCreate();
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
            currentScene?.OnExit();
            currentScene = nextScene;
            nextScene = null;
            currentScene?.OnEnter();
        }

        /// <summary>
        /// Updates the current scene. If a scene change has been requested, it switches to the new scene first.<br/>
        /// </summary>
        public static void Update()
        {
            if (nextScene != null)
                SwitchScene();
            currentScene?.Update();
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

    }
    /// <summary>
    /// The context in which a game section runs.<br/>
    /// This is usually an in-game area, level, or menu.
    /// </summary>
    public abstract class Scene
    {
        /// <summary>
        /// The name of the <see cref="Scene"/>
        /// </summary>
        public virtual string Name => GetType().Name;
        /// <summary>
        /// The list of <see cref="GameObject"/>s in and managed by this <see cref="Scene"/>.
        /// </summary>
        public List<GameObject> GameObjects { get; private set; } = [];
        /// <summary>
        /// The list of <see cref="UIObject"/>s in and managed by this <see cref="Scene"/>.
        /// </summary>
        public List<UIObject> UIObjects { get; private set; } = [];

        /// <summary>
        /// Called once when the scene is created
        /// </summary>
        public virtual void OnCreate() { }

        /// <summary>
        /// Called every time the scene is activated
        /// </summary>
        public virtual void OnEnter() { }

        /// <summary>
        /// Called every time the scene is deactivated
        /// </summary>
        public virtual void OnExit() { }

        /// <summary>
        /// Called once when the scene is removed permanently
        /// </summary>
        public virtual void OnDestroy() { }

        /// <summary>
        /// The main update loop for the scene, called every frame
        /// </summary>
        public virtual void Update()
        {
            foreach (var obj in GameObjects)
            {
                if (obj.Enabled)
                {
                    obj.Update();
                    obj.UpdateComponents();
                }
            }
        }
        /// <summary>
        /// The main interval update loop for the scene, called between every frame
        /// </summary>
        public virtual void IntervalUpdate()
        {
            foreach (var obj in GameObjects)
            {
                if (obj.Enabled)
                {
                    obj.IntervalUpdate();
                    obj.IntervalUpdateComponents();
                }
            }
        }

        /// <summary>
        /// Used to draw the scene's background. <br/>
        /// Rendered behind all other content
        /// </summary>
        public virtual void DrawBackground() { }
        /// <summary>
        /// Used to draw the scene's main content, in world space
        /// </summary>
        public virtual void Draw() 
        { 
            foreach (var obj in GameObjects)
            {
                if (obj.Visible)
                {
                    obj.Draw();
                    obj.DrawComponents();
                }
            }
        }
        /// <summary>
        /// Used to draw the scene's UI elements, in screen space.<br/>
        /// Rendered in front of the main content.
        /// </summary>
        public virtual void DrawUI() { }
        /// <summary>
        /// Used to draw debug information for the scene.<br/>
        /// Rendered in front of all other content.<br/>
        /// Drawn in screen space. For world space, please use <see cref="Camera.WorldToScreenSpace(System.Numerics.Vector2)"/>
        /// </summary>
        public virtual void DrawDebug()
        {
            if (!Debug.DrawGameObjectDebugInfo)
                return;
            foreach (var obj in GameObjects)
            {
                if (obj.DrawDebugInfo)
                {
                    obj.DrawDebug();
                    obj.DrawDebugComponents();
                }
            }
        }
        /// <summary>
        /// Adds a <see cref="GameObject"/> to the scene.
        /// </summary>
        /// <param name="obj">The <see cref="GameObject"/> to add.</param>
        public virtual void AddGameObject(GameObject obj)
        {
            GameObjects.Add(obj);
        }
        /// <summary>
        /// Removes a <see cref="GameObject"/> from the scene.<br/>
        /// If <paramref name="obj"/> is not in the scene, an error is logged.
        /// </summary>
        /// <param name="obj">The object to remove.</param>
        public virtual void RemoveGameObject(GameObject obj) {
            if (!GameObjects.Remove(obj))
            {
                Debug.LogWarning($"GameObject '{obj}' not found in scene '{Name}'");
            }
        }
        /// <summary>
        /// Adds a <see cref="UIObject"/> to the scene.
        /// </summary>
        /// <param name="obj">The <see cref="UIObject"/> to add.</param>
        public virtual void AddUIObject(UIObject obj)
        {
            UIObjects.Add(obj);
        }
        /// <summary>
        /// Removes a <see cref="UIObject"/> from the scene.<br/>
        /// If <paramref name="obj"/> is not in the scene, an error is logged.
        /// </summary>
        /// <param name="obj">The object to remove.</param>
        public virtual void RemoveUIObject(UIObject obj)
        {
            if (!UIObjects.Remove(obj))
            {
                Debug.LogWarning($"UIObject '{obj}' not found in scene '{Name}'");
            }
        }

    }
}
