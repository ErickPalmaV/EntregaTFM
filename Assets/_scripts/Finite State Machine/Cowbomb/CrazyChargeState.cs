using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_Cowbomb
{
    public class CrazyChargeState : State<Cowbomb>
    {
        private Vector3 chargeDirection;

        public CrazyChargeState(Cowbomb enemy, StateMachine<Cowbomb> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
            chargeDirection = (enemy.Player.transform.position - enemy.transform.position).normalized;
            chargeDirection.y = 0f;
            enemy.EneableTriggerCollision(true);
            enemy.SetAnimatorBoolParameter("IsAngry", true);
        }

        public override void Exit()
        {
            enemy.EneableTriggerCollision(false);
            enemy.SetAnimatorBoolParameter("IsAngry");
        }

        public override void Update()
        {
            MoveToPlayer();
        }

        private void MoveToPlayer()
        {
            enemy.transform.position += enemy.RammingSpeed * Time.deltaTime * chargeDirection;
            enemy.RotateTowardsMovement(chargeDirection);

            if (enemy.CheckCollisionWithWall(chargeDirection) || !enemy.CanAttackPlayer())
            {
                stateMachine.ChangeState(enemy.ChaseState);
            }
        }
    }
}
