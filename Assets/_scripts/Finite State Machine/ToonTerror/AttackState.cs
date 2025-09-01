using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class AttackState : State<ToonTerror>
    {
        public AttackState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            enemy.SetAnimatorBoolParameter("IsShooting", true);
        }

        public override void Update()
        {
            enemy.ThrowBombsTimer += Time.deltaTime;
            enemy.RotateToPlayer();
            enemy.AttackWithWeapon();

            if (enemy.ThrowBombsTimer >= enemy.GetTimeToThrowBombs())
            {
                stateMachine.ChangeState(enemy.ThrowBombsState);
            }

            if (!enemy.CanSeePlayer() || !enemy.HasLineOfSight())
            {
                stateMachine.ChangeState(enemy.ChaseState);
            }

            if (enemy.CanRunAway())
            {
                if (enemy.EvaluatePhase(2))
                {
                    stateMachine.ChangeState(enemy.DetonateBombState);
                }
                else
                {
                    stateMachine.ChangeState(enemy.RunAwayState);
                }
            }
        }

        public override void Exit()
        {
            enemy.SetAnimatorBoolParameter("IsShooting");
        }
    }
}
