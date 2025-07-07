using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_Cowbomb
{
    public class AttackState : State<Cowbomb>
    {
        float timer = 0f;

        public AttackState(Cowbomb enemy, StateMachine<Cowbomb> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
            timer = 0f;
        }

        public override void Exit()
        {
            
        }

        public override void Update()
        {
            timer += Time.deltaTime;
            DropBombsToPlayer();

            /*if (enemy.HealthPoints <= 0f)
            {
                stateMachine.ChangeState(enemy.DefeatedState);
            }*/
        }

        private void DropBombsToPlayer()
        {
            if (timer >= enemy.TimeBetweenAttacks)
            {
                Debug.Log("Disparos al Jugador");
                timer = 0f;
            }

            if (enemy.CanCrazyChargePlayer())
            {
                stateMachine.ChangeState(enemy.CrazyChargeState);
            }

            if (!enemy.CanSeePlayer())
            {
                stateMachine.ChangeState(enemy.ChaseState);
            }
        }
    }
}
