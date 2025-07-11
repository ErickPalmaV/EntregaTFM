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
            
        }

        public override void Update()
        {
            enemy.ThrowBombsTimer += Time.deltaTime;
            enemy.RotateToPlayer();
            enemy.AttackWithWeapon();

            if (enemy.ThrowBombsTimer >= enemy.TimeToThrowBombs)
            {
                stateMachine.ChangeState(enemy.ThrowBombsState);
            }

            if (!enemy.CanSeePlayer())
            {
                stateMachine.ChangeState(enemy.ChaseState);
            }

            if (enemy.CanRunAway())
            {
                if (enemy.CurrentPhase == 2)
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

        }
    }
}
