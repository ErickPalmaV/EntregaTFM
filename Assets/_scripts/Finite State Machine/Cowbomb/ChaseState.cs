using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_Cowbomb
{
    public class ChaseState : State<Cowbomb>
    {
        private float timer = 0f;

        public ChaseState(Cowbomb enemy, StateMachine<Cowbomb> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
            timer = 0f;
            enemy.EnableNavMeshAgent(true);
        }

        public override void Exit()
        {
            enemy.EnableNavMeshAgent(false);
        }

        public override void Update()
        {
            timer += Time.deltaTime;
            enemy.MoveToPlayer();

            if (enemy.HasLineOfSight())
            {
                if (timer >= enemy.TimeToCrazyCharge && enemy.CanCrazyChargePlayer())
                {
                    stateMachine.ChangeState(enemy.CrazyChargeState);
                }
                else if (enemy.CanAttackPlayer())
                {
                    stateMachine.ChangeState(enemy.AttackState);
                }
            }
        }
    }
}
