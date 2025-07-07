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
            timer += Time.deltaTime;

            enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, enemy.Player.transform.position, Time.deltaTime * enemy.MovementSpeed);

            /*if (enemy.HealthPoints <= 0f)
            {
                stateMachine.ChangeState(enemy.ExplosiveAttackState);
            }*/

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
