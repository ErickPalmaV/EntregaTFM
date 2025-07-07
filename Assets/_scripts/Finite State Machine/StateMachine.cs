using UnityEngine;

namespace FiniteStateMachine
{
    public class StateMachine<T>
    {
        private State<T> currentState;

        public void Initialize(State<T> startingState)
        {
            currentState = startingState;
            currentState.Enter();
        }

        public void ChangeState(State<T> newState)
        {
            currentState.Exit();
            currentState = newState;
            currentState.Enter();
        }

        public void Update()
        {
            currentState.Update();
        }
    }
}
