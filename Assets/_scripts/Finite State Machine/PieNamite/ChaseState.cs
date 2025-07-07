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
            MoveToPlayer();
        }

        private void MoveToPlayer()
        {
            enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, enemy.Player.transform.position, Time.deltaTime * enemy.MovementSpeed);

            /*if (enemy.HealthPoints <= 0f)
            {
                stateMachine.ChangeState(enemy.ExplosiveAttackState);
            }*/

            if (enemy.CanAttackPlayer())
            {
                stateMachine.ChangeState(enemy.LongJumpState);
            }
        }
    }
}
