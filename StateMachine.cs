using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine
{
    public class StateMachine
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
    public class State
    {
        private readonly HashSet<Capability> allowed = new();
        public bool this[Capability cap] => Allows(cap);

        public event StateEventHandler? OnEnter;
        public event StateEventHandler? OnExit;
        public event StateEventHandler? OnUpdate;
        public delegate void StateEventHandler();

        public State(params Capability[] capabilities)
        {
            foreach (var cap in capabilities)
            {
                allowed.Add(cap);
            }
        }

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
        public void Allow(Capability cap) => allowed.Add(cap);
        public void Block(Capability cap) => allowed.Remove(cap);

        public bool Allows(Capability cap) => allowed.Contains(cap);
    }
    public readonly struct Capability : IEquatable<Capability>
    {
        public string Name { get; }

        public Capability(string name)
        {
            Name = name;
        }

        public bool Equals(Capability other) => Name == other.Name;
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            return obj is Capability capability && Equals(capability);
        }
        public override int GetHashCode() => Name.GetHashCode();
        public override string ToString() => Name;

    }
}
