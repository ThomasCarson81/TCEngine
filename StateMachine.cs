using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine
{
    /// <summary>
    /// An object for managing the <see cref="State"/> of another object.<br/>
    /// Only one <see cref="State"/> may be active at any given time.<br/>
    /// For example, this could be used to manage if a player object is one of many states such as Idle, Walk, Run, Attack, etc.
    /// </summary>
    public class StateMachine
    {
        /// <summary>
        /// The currently active <see cref="State"/> of the <see cref="StateMachine"/>.<br/>
        /// Only one <see cref="State"/> may be active at any given time.
        /// </summary>
        protected State currentState;
        /// <summary>
        /// The current <see cref="State"/> of this <see cref="StateMachine"/>.<br/>
        /// When setting, the previous state is exited and the new state is entered.
        /// </summary>
        public State CurrentState
        {
            get => currentState;
            set
            {
                currentState.Exit();
                currentState = value;
                currentState.Enter();
            }
        }
        /// <summary>
        /// Creates a new <see cref="StateMachine"/>
        /// </summary>
        /// <param name="initialState">The inital <see cref="State"/> for the object to be in. For example, Idle.</param>
        public StateMachine(State initialState)
        {
            currentState = initialState;
            currentState.Enter();
        }
        /// <summary>
        /// Updates the current <see cref="State"/> of the <see cref="StateMachine"/> by calling <see cref="State.Update()"/>
        /// </summary>
        public void Update()
        {
            currentState.Update();
        }
    }
    /// <summary>
    /// A possible state for a <see cref="StateMachine"/>.<br/>
    /// </summary>
    public class State
    {
        private readonly HashSet<Capability> allowed = [];
        /// <summary>
        /// Checks the <see cref="State"/>'s capabilities for <paramref name="cap"/>.
        /// </summary>
        /// <param name="cap">The <see cref="Capability"/> to check for.</param>
        /// <returns>True if this <see cref="State"/> is allows <paramref name="cap"/>, false otherwise.</returns>
        public bool this[Capability cap] => Allows(cap);

        /// <summary>
        /// Event called when this <see cref="State"/> is entered.
        /// </summary>
        public event StateEventHandler? OnEnter;
        /// <summary>
        /// Event called when this <see cref="State"/> is exited.
        /// </summary>
        public event StateEventHandler? OnExit;
        /// <summary>
        /// Event called every frame when the current state of a <see cref="StateMachine"/> is this <see cref="State"/>.
        /// </summary>
        public event StateEventHandler? OnUpdate;
        /// <summary>
        /// An event handler for a state event.
        /// </summary>
        public delegate void StateEventHandler();
        /// <summary>
        /// Initialises a new state with the given capabilities.
        /// </summary>
        /// <param name="capabilities"></param>
        public State(params Capability[] capabilities)
        {
            foreach (var cap in capabilities)
            {
                allowed.Add(cap);
            }
        }
        /// <summary>
        /// Enters this state by invoking all Enter event listeners.<br/>
        /// This should not be called directly except for by a <see cref="StateMachine"/>.
        /// </summary>
        internal void Enter()
        {
            OnEnter?.Invoke();
        }
        /// <summary>
        /// Updates a state by invoking all Update event listeners.<br/>
        /// This should not be called directly except for by a <see cref="StateMachine"/>.
        /// </summary>
        internal void Update()
        {
            OnUpdate?.Invoke();
        }
        /// <summary>
        /// Exits a state by invoking all Exit event listeners.<br/>
        /// This should not be called directly except for by a <see cref="StateMachine"/>.
        /// </summary>
        internal void Exit()
        {
            OnExit?.Invoke();
        }
        /// <summary>
        /// Adds a <see cref="Capability"/> to the <see cref="State"/>'s allowed capabilities.
        /// </summary>
        /// <param name="cap">The <see cref="Capability"/> to allow.</param>
        public void Allow(Capability cap) => allowed.Add(cap);
        /// <summary>
        /// Blocks a <see cref="Capability"/> by removing it from the <see cref="State"/>'s allowed capabilities.
        /// </summary>
        /// <param name="cap">The <see cref="Capability"/> to allow.</param>
        public void Block(Capability cap) => allowed.Remove(cap);
        /// <summary>
        /// Checks if this <see cref="State"/> allows the given <see cref="Capability"/>.
        /// </summary>
        /// <param name="cap">The <see cref="Capability"/> to check for.</param>
        /// <returns>true if this <see cref="State"/> allows <paramref name="cap"/>, otherwise false.</returns>
        public bool Allows(Capability cap) => allowed.Contains(cap);
    }
    /// <summary>
    /// Represents an ability of a <see cref="State"/><br/>
    /// This should be used for examples such as if a player is able to walk while in a UseItem state.
    /// </summary>
    public readonly struct Capability : IEquatable<Capability>
    {
        /// <summary>
        /// The name used to reference this <see cref="Capability"/>.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Initialises a new <see cref="Capability"/>, with the given name.
        /// </summary>
        /// <param name="name">The name used to reference this <see cref="Capability"/>.</param>
        public Capability(string name)
        {
            Name = name;
        }
        /// <summary>
        /// Checks if 2 <see cref="Capability"/> objects are equal to one another by comparing their <see cref="Name"/>s.
        /// </summary>
        /// <param name="other">The other <see cref="Capability"/>.</param>
        /// <returns>true if they are equal, false otherwise.</returns>
        public bool Equals(Capability other) => Name == other.Name;
        /// <summary>
        /// Checks if 2 <see cref="Capability"/> objects are equal to one another by comparing their <see cref="Name"/>s.
        /// </summary>
        /// <param name="obj">The other <see cref="Capability"/>.</param>
        /// <returns>true if they are equal, false otherwise.</returns>
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            return obj is Capability capability && Equals(capability);
        }
        /// <summary>
        /// Gets the <see cref="HashCode"/> of this <see cref="Capability"/>.
        /// </summary>
        /// <returns>The <see cref="HashCode"/> of this <see cref="Capability"/>.</returns>
        public override int GetHashCode() => Name.GetHashCode();
        /// <summary>
        /// Uses the <see cref="Name"/> to represent this <see cref="Capability"/>.
        /// </summary>
        /// <returns><see cref="Name"/> </returns>
        public override string ToString() => Name;
        /// <summary>
        /// Checks if 2 <see cref="Capability"/> objects are equal to one another by comparing their <see cref="Name"/>s.
        /// </summary>
        /// <param name="left">The first <see cref="Capability"/>.</param>
        /// <param name="right">The first <see cref="Capability"/>.</param>
        /// <returns>true if they are equal, false otherwise.</returns>
        public static bool operator ==(Capability left, Capability right)
        {
            return left.Equals(right);
        }
        /// <summary>
        /// Checks if 2 <see cref="Capability"/> objects are not equal to one another by comparing their <see cref="Name"/>s.
        /// </summary>
        /// <param name="left">The first <see cref="Capability"/>.</param>
        /// <param name="right">The first <see cref="Capability"/>.</param>
        /// <returns>true if they are not equal, false otherwise.</returns>
        public static bool operator !=(Capability left, Capability right)
        {
            return !(left == right);
        }
    }
}
