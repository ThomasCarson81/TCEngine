using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.GameObjects;
using TCEngine.States;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// A <see cref="Component"/> for managing the <see cref="State"/> of a <see cref="GameObject"/><br/>
    /// Only one <see cref="State"/> may be active at any given time.<br/>
    /// For example, this could be used to manage if a player object is one of many states such as Idle, Walk, Run, Attack, etc.
    /// </summary>
    public class StateMachine : Component, IUpdatableComponent, IFrameIntervalUpdatableComponent
    {
        /// <summary>
        /// The currently active <see cref="State"/> of the <see cref="StateMachine"/>.<br/>
        /// Only one <see cref="State"/> may be active at any given time.
        /// </summary>
        protected State currentState;
        /// <summary>
        /// The currently queued state to be changed to before the next frame.
        /// </summary>
        protected State? nextState;
        /// <summary>
        /// The current <see cref="State"/> of this <see cref="StateMachine"/>.<br/>
        /// When setting, the previous state is exited and the new state is entered.
        /// </summary>
        public State CurrentState
        {
            get => currentState;
            private set { currentState = value; }
        }
        /// <summary>
        /// Creates a new <see cref="StateMachine"/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> this <see cref="StateMachine"/> holds information about.</param>
        /// <param name="initialState">The inital <see cref="State"/> for the object to be in. For example, Idle.</param>
        public StateMachine(GameObject owner, State initialState)
            : base(owner)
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
        /// <summary>
        /// Queues a state change on the next update cycle to the given state.<br/>
        /// </summary>
        /// <param name="state">The state to change to.</param>
        public void RequestChange(State state)
        {
            nextState = state;
        }
        /// <summary>
        /// Updates the <see cref="StateMachine"/> between every frame, checking for <see cref="State"/> changes.
        /// </summary>
        public void IntervalUpdate()
        {
            // only continue if a state change has been queued
            if (nextState == null)
                return;
            CurrentState.Exit();
            CurrentState = nextState;
            nextState = null;
            CurrentState.Enter();
        }
    }
}
