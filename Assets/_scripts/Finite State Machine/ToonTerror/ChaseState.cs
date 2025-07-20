using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class ChaseState : State<ToonTerror>
    {
        public ChaseState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
            enemy.EnableNavMeshAgent(true);
        }

        public override void Exit()
        {
            enemy.EnableNavMeshAgent(false);
        }

        public override void Update()
        {
            enemy.ThrowBombsTimer += Time.deltaTime;
            enemy.MoveToPlayer();

            if (enemy.ThrowBombsTimer >= enemy.TimeToThrowBombs)
            {
                stateMachine.ChangeState(enemy.ThrowBombsState);
            }

            if (enemy.CanAttackPlayer())
            {
                stateMachine.ChangeState(enemy.AttackState);
            }
        }
    }
}
