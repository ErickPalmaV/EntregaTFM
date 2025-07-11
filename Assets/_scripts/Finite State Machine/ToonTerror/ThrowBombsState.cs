using Enemy;
using FiniteStateMachine;
using TMPro;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class ThrowBombsState : State<ToonTerror>
    {
        private int bombsThrown;
        private float throwTimer = 0f;
        private bool reachedPoint = false;
        private Vector3 lastPosition;

        public ThrowBombsState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            lastPosition = enemy.transform.position;
            enemy.ThrowBombsTimer = 0f;
            bombsThrown = 0;
            throwTimer = 0f;
            reachedPoint = false;
        }

        public override void Update()
        {
            if (!reachedPoint)
            {
                MoveTo(enemy.TargetPositionToThrowBombs.position);
                if (Vector3.Distance(enemy.transform.position, enemy.TargetPositionToThrowBombs.position) < 0.1f)
                {
                    reachedPoint = true;
                }
            }
            else
            {
                throwTimer += Time.deltaTime;
                enemy.RotateToPlayer();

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
                        if (Vector3.Distance(enemy.transform.position, lastPosition) < 0.1f)
                        {
                            stateMachine.ChangeState(enemy.ChaseState);
                        }
                        else
                        {
                            MoveTo(lastPosition);
                        }
                    }
                }
            }
        }

        public override void Exit()
        {

        }

        private void MoveTo(Vector3 targetPosition)
        {
            enemy.transform.position = Vector3.MoveTowards(
                enemy.transform.position,
                targetPosition,
                (enemy.FastestSpeed) * Time.deltaTime
            );
        }

        private void ThrowBomb()
        {
            if (enemy.BombPrefab != null)
            {
                Vector3 direction = (enemy.Player.position - enemy.transform.position).normalized;
                Quaternion rotation = Quaternion.LookRotation(direction);

                GameObject bomb = GameObject.Instantiate(enemy.BombPrefab, enemy.transform.position, rotation);
                bomb.transform.localScale = Vector3.one * 5f;
                bomb.AddComponent<Rigidbody>();
                if (bomb.TryGetComponent<Rigidbody>(out var rb))
                {
                    rb.linearVelocity = direction * 20f;
                }
            }
        }
    }
}
