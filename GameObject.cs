using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.Components;
using TCEngine.Scenes;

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
            OnCreate();
        }

        /// <summary>
        /// Called when the GameObject is created<br/>
        /// Please remember to call base.OnCreate() in any child class overrides
        /// </summary>
        public virtual void OnCreate()
        {
            OwningScene?.AddGameObject(this);
        }

        /// <summary>
        /// Called when the GameObject is destroyed<br/>
        /// Please remember to call base.OnDestroy() in any child class overrides
        /// </summary>
        public virtual void OnDestroy()
        {
            OwningScene?.RemoveGameObject(this);
        }

        /// <summary>
        /// Called every frame to update the GameObject's logic
        /// </summary>
        public virtual void Update() { }
        /// <summary>
        /// Called between every frame to update the GameObject's frame-interval logic
        /// </summary>
        public virtual void IntervalUpdate() { }
        /// <summary>
        /// Called every frame to draw the GameObject
        /// </summary>
        public virtual void Draw() { }
        /// <summary>
        /// Called every frame to draw debug information for the GameObject<br/>
        /// Can be disabled using <see cref="DrawDebugInfo"/> or using <see cref="Debug.DrawGameObjectDebugInfo"/>
        /// </summary>
        public virtual void DrawDebug() { }
        /// <summary>
        /// Invokes the Draw method of all enabled drawable components attached to this GameObject
        /// </summary>
        public void DrawComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IDrawableComponent drawableComponent)
                {
                    drawableComponent.Draw();
                }
            }
        }
        /// <summary>
        /// Invokes the DrawDebug method of all enabled debug drawable components attached to this GameObject
        /// </summary>
        public void DrawDebugComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IDebugDrawableComponent debugDrawableComponent)
                {
                    debugDrawableComponent.DrawDebug();
                }
            }
        }
        /// <summary>
        /// Invokes the Update method of all enabled updatable components attached to this GameObject
        /// </summary>
        public void UpdateComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IUpdatableComponent updatableComponent)
                {
                    updatableComponent.Update();
                }
            }
        }
        /// <summary>
        /// Invokes the IntervalUpdate method of all enabled interval updatable components attached to this GameObject
        /// </summary>
        public void IntervalUpdateComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IFrameIntervalUpdatableComponent intervalUpdatableComponent)
                {
                    intervalUpdatableComponent.IntervalUpdate();
                }
            }
        }
        /// <summary>
        /// Attaches a <see cref="Component"/> to this <see cref="GameObject"/>.
        /// </summary>
        /// <typeparam name="T">The type (subclass) of <see cref="Component"/> to attach.</typeparam>
        /// <param name="component">The <see cref="Component"/> to attach.</param>
        public void Attach<T>(T component) where T : Component
        {
            components.Add(component);
        }
        /// <summary>
        /// Detaches a <see cref="Component"/> from this <see cref="GameObject"/>.
        /// </summary>
        /// <param name="component">The <see cref="Component"/> to detach.</param>
        public void Detach(Component component)
        {
            component.Detach();
            components.Remove(component);
        }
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
    }
}
