using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.GameObjects;
using TCEngine.Components;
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
        /// The main <see cref="Camera"/> for the <see cref="Scene"/>.<br/>
        /// Used to draw in world space.
        /// </summary>
        public Camera MainCamera = new(); // not get set so as to be able to access camera properties 

        /// <summary>
        /// Called to create the <see cref="Scene"/>
        /// </summary>
        internal void Create()
        {
            OnCreate();
        }
        /// <summary>
        /// Called once when the scene is created
        /// </summary>
        public virtual void OnCreate() { }
        internal void Enter()
        {
            Camera.Active = MainCamera;
            OnEnter();
        }
        /// <summary>
        /// Called every time the scene is activated
        /// </summary>
        public virtual void OnEnter() { }
        internal void Exit()
        {
            OnExit();
        }
        /// <summary>
        /// Called every time the scene is deactivated
        /// </summary>
        public virtual void OnExit() { }
        internal void Destroy()
        {
            OnDestroy();
        }
        /// <summary>
        /// Called once when the scene is removed permanently
        /// </summary>
        public virtual void OnDestroy() { }
        /// <summary>
        /// The main update loop for the scene, called every frame
        /// </summary>
        internal void Update()
        {
            foreach (GameObject obj in GameObjects)
            {
                if (obj.Enabled)
                {
                    obj.Update();
                    obj.UpdateComponents();
                }
            }
            MainCamera.Update();
            OnUpdate();
        }
        /// <summary>
        /// Called every frame after the <see cref="Scene"/> updates its <see cref="GameObject"/>s.
        /// </summary>
        public virtual void OnUpdate() { }
        /// <summary>
        /// Called every frame to update <see cref="UIObject"/>s.
        /// </summary>
        internal void UpdateUI()
        {
            foreach (UIObject uiObj in UIObjects)
            {
                if (uiObj.Enabled)
                {
                    uiObj.Update();
                }
            }
            OnUpdateUI();
        }
        /// <summary>
        /// Called every frame after <see cref="UpdateUI"/> updates <see cref="UIObject"/>s.
        /// </summary>
        public virtual void OnUpdateUI() { }
        /// <summary>
        /// The main interval update loop for the scene, called between every frame
        /// </summary>
        internal void IntervalUpdate()
        {
            foreach (var obj in GameObjects)
            {
                if (obj.Enabled)
                {
                    obj.IntervalUpdate();
                    obj.IntervalUpdateComponents();
                }
            }
            OnIntervalUpdate();
        }
        /// <summary>
        /// Called between every frame after the <see cref="Scene"/> updates its <see cref="Component"/>s' interval logic.
        /// </summary>
        public virtual void OnIntervalUpdate() { }
        /// <summary>
        /// Used to draw the scene's background. <br/>
        /// Rendered behind all other content
        /// </summary>
        internal void DrawBackground()
        {
            Screen.DrawBackground();
            OnDrawBackground();
        }
        /// <summary>
        /// Called after <see cref="DrawBackground"/> is finished.
        /// </summary>
        public virtual void OnDrawBackground() { }
        /// <summary>
        /// Used to draw the scene's main content, in world space
        /// </summary>
        internal void Draw() 
        {
            MainCamera.BeginMode();
            foreach (GameObject obj in GameObjects)
            {
                if (obj.Visible)
                {
                    obj.Draw();
                    obj.DrawComponents();
                }
            }
            Camera.EndMode();
            OnDraw();
        }
        /// <summary>
        /// Called after <see cref="Draw"/> is finished.
        /// Used to draw the scene's main content, in world space
        /// </summary>
        public virtual void OnDraw() { }
        /// <summary>
        /// Used to draw the scene's UI elements, in screen space.<br/>
        /// Rendered in front of the main content.
        /// </summary>
        internal void DrawUI()
        {
            foreach (UIObject uiObj in UIObjects)
            {
                if (uiObj.Enabled)
                    uiObj.Draw();
            }
            OnDrawUI();
        }
        /// <summary>
        /// Called after <see cref="DrawUI"/> to draw UI elements, in screen space.<br/>
        /// Rendered in front of the main content.
        /// </summary>
        public virtual void OnDrawUI() { }
        /// <summary>
        /// Used to draw debug information for the scene.<br/>
        /// Rendered in front of all other content.<br/>
        /// Drawn in screen space.
        /// </summary>
        internal void DrawDebug()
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
            OnDrawDebug();
        }
        /// <summary>
        /// Called after <see cref="DrawDebug"/> to draw debug information for the scene.<br/>
        /// Rendered in front of all other content.<br/>
        /// Drawn in screen space. For world space, please use <see cref="Camera.WorldToScreenSpace(System.Numerics.Vector2)"/>
        /// </summary>
        public virtual void OnDrawDebug() { }
        /// <summary>
        /// Adds a <see cref="GameObject"/> to the scene.
        /// </summary>
        /// <param name="obj">The <see cref="GameObject"/> to add.</param>
        internal void AddGameObject(GameObject obj)
        {
            GameObjects.Add(obj);
            OnAddGameObject();
        }
        /// <summary>
        /// Called after <see cref="AddGameObject(GameObject)"/> is finished.
        /// </summary>
        public virtual void OnAddGameObject() { }
        /// <summary>
        /// Removes a <see cref="GameObject"/> from the scene.<br/>
        /// If <paramref name="obj"/> is not in the scene, an error is logged.
        /// </summary>
        /// <param name="obj">The object to remove.</param>
        internal void RemoveGameObject(GameObject obj) {
            if (!GameObjects.Remove(obj))
            {
                Debug.LogWarning($"GameObject '{obj}' not found in scene '{Name}'");
            }
            OnRemoveGameObject();
        }
        /// <summary>
        /// Called after <see cref="RemoveGameObject(GameObject)"/> is finished.
        /// </summary>
        public virtual void OnRemoveGameObject() { }
        /// <summary>
        /// Adds a <see cref="UIObject"/> to the scene.
        /// </summary>
        /// <param name="obj">The <see cref="UIObject"/> to add.</param>
        internal void AddUIObject(UIObject obj)
        {
            UIObjects.Add(obj);
            OnAddUIObject();
        }
        /// <summary>
        /// Called after <see cref="AddUIObject(UIObject)"/> is finished.
        /// </summary>
        public virtual void OnAddUIObject() { }
        /// <summary>
        /// Removes a <see cref="UIObject"/> from the scene.<br/>
        /// If <paramref name="obj"/> is not in the scene, an error is logged.
        /// </summary>
        /// <param name="obj">The object to remove.</param>
        internal void RemoveUIObject(UIObject obj)
        {
            if (!UIObjects.Remove(obj))
            {
                Debug.LogWarning($"UIObject '{obj}' not found in scene '{Name}'");
            }
            OnRemoveUIObject();
        }
        /// <summary>
        /// Called after <see cref="RemoveUIObject(UIObject)"/> is finished.
        /// </summary>
        public virtual void OnRemoveUIObject() { }
    }
}
