using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class ThrowBombsState : State<ToonTerror>
    {
        private int bombsThrown;
        private float throwTimer = 0f;
        private bool reachedPoint = false;

        public ThrowBombsState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            bombsThrown = 0;
            throwTimer = 0f;
            reachedPoint = false;
        }

        public override void Update()
        {
            if (!reachedPoint)
            {
                MoveToTargetPoint();
            }
            else
            {
                throwTimer += Time.deltaTime;

                if (bombsThrown < enemy.BombsToThrow && throwTimer >= enemy.TimeBetweenThrowBombs)
                {
                    ThrowBomb();
                    bombsThrown++;
                    throwTimer = 0f;
                }

                if (bombsThrown >= enemy.BombsToThrow)
                {
                    if (enemy.CurrentPhase == 2)
                    {
                        stateMachine.ChangeState(enemy.ThrowMinesState);
                    }
                    else
                    {
                        stateMachine.ChangeState(enemy.AttackState);
                    }
                }
            }
        }

        public override void Exit()
        {

        }

        private void MoveToTargetPoint()
        {
            enemy.transform.position = Vector3.MoveTowards(
                enemy.transform.position,
                enemy.TargetPositionToThrowBombs.position,
                (enemy.MovementSpeed * 2f) * Time.deltaTime
            );

            if (Vector3.Distance(enemy.transform.position, enemy.TargetPositionToThrowBombs.position) < 0.1f)
            {
                reachedPoint = true;
            }
        }

        private void ThrowBomb()
        {
            if (enemy.BombPrefab != null)
            {
                Vector3 direction = (enemy.Player.position - enemy.transform.position).normalized;
                Quaternion rotation = Quaternion.LookRotation(direction);

                GameObject bomb = GameObject.Instantiate(enemy.BombPrefab, enemy.transform.position, rotation);
                if (bomb.TryGetComponent<Rigidbody>(out var rb))
                {
                    rb.linearVelocity = direction * 8f;
                }
            }
        }
    }
}
