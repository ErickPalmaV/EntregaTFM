using UnityEngine;

namespace FiniteStateMachine
{
    public abstract class State<T>
    {
        protected T enemy;
        protected StateMachine<T> stateMachine;

        public State(T enemy, StateMachine<T> stateMachine)
        {
            this.enemy = enemy;
            this.stateMachine = stateMachine;
        }

        public abstract void Enter();

        public abstract void Update();

        public abstract void Exit();
    }
}
