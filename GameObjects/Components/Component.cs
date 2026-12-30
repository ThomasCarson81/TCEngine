using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.GameObjects;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// Components are modular pieces of functionality that can be attached to <see cref="GameObject"/>s to give them specific behaviors or properties.<br/>
    /// Users can create custom components by inheriting from this class.<br/>
    /// </summary>
    public abstract class Component
    {
        /// <summary>
        /// Whether this <see cref="Component"/> is to be simulated (updated and drawn) by the game.
        /// </summary>
        public bool Enabled { get; set; } = true;
        /// <summary>
        /// The <see cref="GameObject"/> this <see cref="Component"/> should be attached to.
        /// </summary>
        public GameObject? Owner { get; private set; }
        /// <summary>
        /// A component that can be attached to a <see cref="GameObject"/><br/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to be attached to.</param>
        public Component(GameObject owner)
        {
            Attach(owner);
        }
        /// <summary>
        /// Attaches the component to <paramref name="owner"/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to attach this component to.</param>
        internal void Attach(GameObject owner)
        {
            Owner = owner;
            owner.Attach(this);
            OnAttach();
        }
        /// <summary>
        /// Detaches the component from <see cref="Owner"/>
        /// </summary>
        internal void Detach()
        {
            Owner?.Detach(this);
            Owner = null;
            OnDetach();
        }
        /// <summary>
        /// Called when the component is attached to <see cref="Owner"/><br/>
        /// </summary>
        protected virtual void OnAttach() { }
        /// <summary>
        /// Called when the component is detached from <see cref="Owner"/><br/>
        /// </summary>
        protected virtual void OnDetach() { }
    }
}
