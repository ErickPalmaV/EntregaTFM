using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class AttackState : State<ToonTerror>
    {
        bool canShoot = false;
        float shootTimer = 0f;
        float throwBombsTimer = 0f;

        public AttackState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            shootTimer = 0f;
            throwBombsTimer = 0f;
            canShoot = false;
        }

        public override void Update()
        {
            shootTimer += Time.deltaTime;
            throwBombsTimer += Time.deltaTime;

            if (throwBombsTimer >= enemy.TimeToThrowBombs)
            {
                stateMachine.ChangeState(enemy.ThrowBombsState);
            }

            if (canShoot)
            {
                ShootToPlayer();
            }
            else
            {
                MoveToPlayer();
            }
        }

        public override void Exit()
        {

        }

        private void MoveToPlayer()
        {
            enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, enemy.Player.transform.position, Time.deltaTime * enemy.MovementSpeed);

            if (enemy.CanAttackPlayer())
            {
                canShoot = true;
            }
        }

        private void ShootToPlayer()
        {
            if (shootTimer >= enemy.TimeBetweenAttacks)
            {
                Shoot();
                shootTimer = 0f;
            }

            if (!enemy.CanSeePlayer())
            {
                canShoot = false;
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

        private void Shoot()
        {
            for (int i = 0; i < enemy.NumberOfAttacks; i++)
            {
                Debug.Log("Disparos al Jugador");
            }
        }
    }
}
