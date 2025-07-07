using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class DefeatedState : State<ToonTerror>
    {
        public DefeatedState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            Death();
        }

        public override void Update()
        {

        }

        public override void Exit()
        {

        }

        private void Death()
        {
            GameObject.Destroy(enemy.gameObject);
        }
    }
}
