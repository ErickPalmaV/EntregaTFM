using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class RunAwayState : State<ToonTerror>
    {
        public RunAwayState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            
        }

        public override void Update()
        {
            MoveToAttack();
        }

        public override void Exit()
        {

        }

        private void MoveToAttack()
        {
            Vector3 awayDirection = (enemy.transform.position - enemy.Player.position).normalized;
            awayDirection.y = 0;
            enemy.RotateTowardsMovement(awayDirection);
            enemy.transform.position += enemy.RunAwaySpeed * Time.deltaTime * awayDirection;

            if (!enemy.CanAttackPlayer())
            {
                stateMachine.ChangeState(enemy.ChaseState);
            }
        }
    }
}
