using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_PieNamite
{
    public class DefeatedState : State<PieNamite>
    {
        public DefeatedState(PieNamite enemy, StateMachine<PieNamite> stateMachine) : base(enemy, stateMachine)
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
