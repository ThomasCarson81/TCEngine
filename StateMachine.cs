using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine
{
    class StateMachine
    {
        protected State currentState;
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
        public StateMachine(State initialState)
        {
            currentState = initialState;
            currentState.Enter();
        }
        public void Update()
        {
            currentState.Update();
        }

    }
    public class StateProperties
    {
        bool canMove;
        bool canAttack;
        bool canJump;
        bool canFly;
        bool isInvincible;
        bool canSwim;
        bool canClimb;
        bool canCrouch;
        bool canDash;
        bool canSprint;

        public static readonly StateProperties Default = new();

        public StateProperties(bool canMove = true, bool canAttack = true, bool canJump = true,
            bool canFly = false, bool isInvincible = false, bool canSwim = false,
            bool canClimb = false, bool canCrouch = false, bool canDash = false,
            bool canSprint = false)
        {
            this.canMove = canMove;
            this.canAttack = canAttack;
            this.canJump = canJump;
            this.canFly = canFly;
            this.isInvincible = isInvincible;
            this.canSwim = canSwim;
            this.canClimb = canClimb;
            this.canCrouch = canCrouch;
            this.canDash = canDash;
            this.canSprint = canSprint;
        }

    }
    public class State
    {
        public StateProperties? properties;
        public event StateEventHandler? OnEnter;
        public event StateEventHandler? OnExit;
        public event StateEventHandler? OnUpdate;
        public delegate void StateEventHandler();

        public void Enter()
        {
            OnEnter?.Invoke();
        }
        public void Update()
        {
            OnUpdate?.Invoke();
        }
        public void Exit()
        {
            OnExit?.Invoke();
        }   
    }
}
