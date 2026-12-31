using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.GameObjects.Components;
using TCEngine.SceneManagement;

namespace TCEngine.GameObjects
{
    /// <summary>
    /// Represents an object in a game.<br/>
    /// Automatically managed, updated, and rendered by the engine.
    /// </summary>
    public abstract class GameObject
    {
        /// <summary>
        /// The <see cref="Scene"/> that this <see cref="GameObject"/> belongs to.
        /// </summary>
        public Scene? OwningScene { get; private set; }
        private readonly List<Component> components = [];
        /// <summary>
        /// Whether this <see cref="GameObject"/> is to be simulated (updated and drawn) by the game.
        /// </summary>
        public bool Enabled { get; set; } = true;
        /// <summary>
        /// Whether this <see cref="GameObject"/> should be drawn to the screen.
        /// </summary>
        public bool Visible { get; set; } = true;
        /// <summary>
        /// Whether to draw debug information from this <see cref="GameObject"/> to the screen.
        /// </summary>
        public bool DrawDebugInfo { get; set; } = false;

        /// <summary>
        /// Instantiate a new GameObject in the specified scene<br/>
        /// Please remember to call base() in any child class constructors
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> that this <see cref="GameObject"/> belongs to.</param>
        /// <param name="enabled">Whether this <see cref="GameObject"/> is to be simulated (updated and drawn) by the game.</param>
        /// <param name="visible">Whether this <see cref="GameObject"/> should be drawn to the screen.</param>
        /// <param name="drawDebug">Whether to draw debug information from this <see cref="GameObject"/> to the screen.</param>
        public GameObject(Scene scene, bool enabled, bool visible, bool drawDebug)
        {
            OwningScene = scene;
            Enabled = enabled;
            Visible = visible;
            DrawDebugInfo = drawDebug;
            Create();
        }

        /// <summary>
        /// Adds the <see cref="GameObject"/> to <see cref="OwningScene"/>.
        /// </summary>
        internal void Create()
        {
            OwningScene?.AddGameObject(this);
            OnCreate();
        }
        /// <summary>
        /// Called when the <see cref="GameObject"/> is created.<br/>
        /// </summary>
        public virtual void OnCreate() { }

        /// <summary>
        /// Removes the <see cref="GameObject"/> from <see cref="OwningScene"/>.
        /// </summary>
        internal void Destroy()
        {
            OwningScene?.RemoveGameObject(this);
        }
        /// <summary>
        /// Called when the <see cref="GameObject"/> is destroyed.<br/>
        /// </summary>
        public virtual void OnDestroy() { }
        /// <summary>
        /// Updates the <see cref="GameObject"/>'s logic
        /// </summary>
        internal void Update()
        {
            OnUpdate();
        }
        /// <summary>
        /// Called every frame to update the <see cref="GameObject"/>'s logic
        /// </summary>
        public virtual void OnUpdate() { }
        /// <summary>
        /// Updates the <see cref="GameObject"/>'s frame-interval logic
        /// </summary>
        internal void IntervalUpdate()
        {
            OnIntervalUpdate();
        }
        /// <summary>
        /// Called between every frame to update the <see cref="GameObject"/>'s frame-interval logic
        /// </summary>
        public virtual void OnIntervalUpdate() { }
        /// <summary>
        /// Draws the <see cref="GameObject"/>.
        /// </summary>
        internal void Draw()
        {
            OnDraw();
        }
        /// <summary>
        /// Called every frame to draw the <see cref="GameObject"/>.
        /// </summary>
        public virtual void OnDraw() { }
        /// <summary>
        /// Draws debug information for the <see cref="GameObject"/><br/>
        /// Can be disabled using <see cref="DrawDebugInfo"/> or using <see cref="Debug.DrawGameObjectDebugInfo"/>
        /// </summary>
        internal void DrawDebug()
        {
            OnDrawDebug();
        }
        /// <summary>
        /// Called every frame to draw debug information for the <see cref="GameObject"/><br/>
        /// Can be disabled using <see cref="DrawDebugInfo"/> or using <see cref="Debug.DrawGameObjectDebugInfo"/>
        /// </summary>
        public virtual void OnDrawDebug() { }
        /// <summary>
        /// Invokes the Draw method of all enabled drawable components attached to this GameObject
        /// </summary>
        internal void DrawComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IDrawableComponent drawableComponent)
                {
                    drawableComponent.Draw();
                }
            }
            OnDrawComponents();
        }
        /// <summary>
        /// Called after <see cref="DrawComponents"/> is finished.
        /// </summary>
        public virtual void OnDrawComponents() { }
        /// <summary>
        /// Invokes the DrawDebug method of all enabled debug drawable components attached to this <see cref="GameObject"/>.
        /// </summary>
        internal void DrawDebugComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IDebugDrawableComponent debugDrawableComponent)
                {
                    debugDrawableComponent.DrawDebug();
                }
            }
            OnDrawDebugComponents();
        }
        /// <summary>
        /// Called after <see cref="DrawDebugComponents"/> is finished.
        /// </summary>
        public virtual void OnDrawDebugComponents() { }
        /// <summary>
        /// Invokes the Update method of all enabled updatable components attached to this <see cref="GameObject"/>.
        /// </summary>
        internal void UpdateComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IUpdatableComponent updatableComponent)
                {
                    updatableComponent.Update();
                }
            }
            OnUpdateComponents();
        }
        /// <summary>
        /// Called after <see cref="UpdateComponents"/> is finished.
        /// </summary>
        public virtual void OnUpdateComponents() { }
        /// <summary>
        /// Invokes the IntervalUpdate method of all enabled interval updatable components attached to this GameObject
        /// </summary>
        internal void IntervalUpdateComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IFrameIntervalUpdatableComponent intervalUpdatableComponent)
                {
                    intervalUpdatableComponent.IntervalUpdate();
                }
            }
            OnIntervalUpdateComponents();
        }
        /// <summary>
        /// Called after <see cref="IntervalUpdateComponents"/> is finished.
        /// </summary>
        public virtual void OnIntervalUpdateComponents() { }
        /// <summary>
        /// Attaches a <see cref="Component"/> to this <see cref="GameObject"/>.
        /// </summary>
        /// <typeparam name="T">The type (subclass) of <see cref="Component"/> to attach.</typeparam>
        /// <param name="component">The <see cref="Component"/> to attach.</param>
        internal void Attach<T>(T component) where T : Component
        {
            components.Add(component);
            OnAttach();
        }
        /// <summary>
        /// Called after <see cref="Attach{T}(T)"/> is finished.
        /// </summary>
        public virtual void OnAttach() { }
        /// <summary>
        /// Detaches a <see cref="Component"/> from this <see cref="GameObject"/>.
        /// </summary>
        /// <param name="component">The <see cref="Component"/> to detach.</param>
        internal void Detach(Component component)
        {
            components.Remove(component);
            OnDetach();
        }
        /// <summary>
        /// Called after <see cref="Detach(Component)"/> is finished.
        /// </summary>
        public virtual void OnDetach() { }
        /// <summary>
        /// Retrieves a <see cref="Component"/> from the <see cref="GameObject"/>'s attached <see cref="Component"/>s
        /// </summary>
        /// <typeparam name="T">The type (subclass) of <see cref="Component"/> to retrieve.</typeparam>
        /// <param name="logNotFound">Log an error to the console if the <see cref="Component"/> is not found.<br/>Defaults to true.</param>
        /// <returns>The <see cref="Component"/> found in the <see cref="GameObject"/>, or null if it is not found.</returns>
        public T? GetComponent<T>(bool logNotFound = true) where T : Component
        {
            foreach (Component comp in components)
            {
                if (comp is T tComp)
                {
                    return tComp;
                }
            }
            if (logNotFound)
                Debug.LogError($"Component of type {typeof(T).Name} not found on GameObject.");
            return null;
        }
        internal void UpdateSoundPitches()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is AudioSource audioSource)
                {
                    Debug.LogInfo("Updating sound pitch for AudioSource on GameObject: " + this.GetType().Name);
                    audioSource.UpdateSoundPitch();
                }
            }
        }
    }
}
