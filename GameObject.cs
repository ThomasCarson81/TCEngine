using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.Scenes;

namespace TCEngine.GameObjects
{
    public abstract class GameObject
    {
        public Scene? owningScene;
        private readonly List<Component> components = new();
        public bool Enabled { get; set; } = true;
        public bool Visible { get; set; } = true;
        public bool DrawDebugInfo { get; set; } = false;

        /// <summary>
        /// Instantiate a new GameObject in the specified scene<br/>
        /// Please remember to call base() in any child class constructors
        /// </summary>
        /// <param name="scene"></param>
        public GameObject(Scene scene, bool enabled, bool visible, bool drawDebug)
        {
            owningScene = scene;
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
            owningScene?.AddGameObject(this);
        }

        /// <summary>
        /// Called when the GameObject is destroyed<br/>
        /// Please remember to call base.OnDestroy() in any child class overrides
        /// </summary>
        public virtual void OnDestroy()
        {
            owningScene?.RemoveGameObject(this);
        }

        /// <summary>
        /// Called every frame to update the GameObject's logic
        /// </summary>
        public virtual void Update() { }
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
        protected void DrawComponents()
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
        /// Invokes the Update method of all enabled updatable components attached to this GameObject
        /// </summary>
        protected void UpdateComponents()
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
        /// Invokes the DrawDebug method of all enabled debug drawable components attached to this GameObject
        /// </summary>
        protected void DrawDebugComponents()
        {
            foreach (Component comp in components)
            {
                if (comp.Enabled && comp is IDebugDrawableComponent debugDrawableComponent)
                {
                    debugDrawableComponent.DrawDebug();
                }
            }
        }
        public T Attach<T>(T component) where T : Component
        {
            component.Attach(this);
            components.Add(component);
            return component;
        }
        public void Detach(Component component)
        {
            component.Detach();
            components.Remove(component);
        }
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
