using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace TCEngine.GameObjects
{
    public abstract class Component
    {
        public bool Enabled { get; set; } = true;
        public GameObject? Owner { get; private set; }

        public Component(GameObject owner)
        {
            Attach(owner);
        }

        internal void Attach(GameObject owner)
        {
            Owner = owner;
            OnAttach();
        }

        internal void Detach()
        {
            OnDetach();
            Owner = null;
        }

        protected virtual void OnAttach() { }
        protected virtual void OnDetach() { }
    }

    public interface IUpdatableComponent
    {
        void Update();
    }

    public interface IDrawableComponent
    {
        void Draw();
    }

    public interface IDebugDrawableComponent
    {
        void DrawDebug();
    }
}
