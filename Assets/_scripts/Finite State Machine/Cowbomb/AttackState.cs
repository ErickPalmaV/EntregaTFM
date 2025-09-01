using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_Cowbomb
{
    public class AttackState : State<Cowbomb>
    {
        public AttackState(Cowbomb enemy, StateMachine<Cowbomb> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
            enemy.SetAnimatorBoolParameter("IsShooting", true);
        }

        public override void Exit()
        {
            enemy.SetAnimatorBoolParameter("IsShooting");
        }

        public override void Update()
        {
            enemy.RotateToPlayer();
            DropBombsToPlayer();
        }

        private void DropBombsToPlayer()
        {
            enemy.AttackWithWeapon();

            if (enemy.CanCrazyChargePlayer())
            {
                stateMachine.ChangeState(enemy.CrazyChargeState);
            }

            if (!enemy.CanSeePlayer() || !enemy.HasLineOfSight())
            {
                stateMachine.ChangeState(enemy.ChaseState);
            }
        }
    }
}
