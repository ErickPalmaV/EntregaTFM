using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_Cowbomb
{
    public class DefeatedState : State<Cowbomb>
    {
        public DefeatedState(Cowbomb enemy, StateMachine<Cowbomb> stateMachine) : base(enemy, stateMachine)
        {
        }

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
