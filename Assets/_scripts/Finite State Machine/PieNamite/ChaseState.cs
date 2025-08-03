using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_PieNamite
{
    public class ChaseState : State<PieNamite>
    {
        public ChaseState(PieNamite enemy, StateMachine<PieNamite> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
           
        }

        public override void Exit()
        {
            
        }

        public override void Update()
        {
            enemy.MoveToPlayer();

            if (enemy.CanAttackPlayer() && enemy.HasLineOfSight())
            {
                stateMachine.ChangeState(enemy.LongJumpState);
            }
        }
    }
}
