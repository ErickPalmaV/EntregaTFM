using _scripts.Weapons;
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
        private readonly float launchAngle = 45f;

        public ThrowBombsState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            enemy.EnableNavMeshAgent(true);
            enemy.SetNavMeshSpeed(enemy.GetFastestSpeed());
            enemy.SetSetNavMeshDestination(enemy.TargetPositionToThrowBombs.position);
            enemy.ThrowBombsTimer = 0f;
            bombsThrown = 0;
            throwTimer = 0f;
            reachedPoint = false;
        }

        public override void Update()
        {
            if (!reachedPoint)
            {
                if (enemy.NavMeshIsStopped())
                {
                    reachedPoint = true;
                    enemy.EnableNavMeshAgent(false);
                    enemy.SetAnimatorBoolParameter("IsThrowing", true);
                }
            }
            else
            {
                throwTimer += Time.deltaTime;
                enemy.RotateToPlayer();

                if (throwTimer >= enemy.GetTimeBetweenThrowBombs())
                {
                    if (bombsThrown < enemy.GetBombsToThrow())
                    {
                        enemy.SetAnimatorTriggerParameter("Throw");
                        ThrowBomb();
                        bombsThrown++;
                        throwTimer = 0f;
                    }
                    else
                    {
                        if (enemy.EvaluatePhase(2))
                        {
                            stateMachine.ChangeState(enemy.ThrowMinesState);
                        }
                        else
                        {
                            stateMachine.ChangeState(enemy.ChaseState);
                        }
                    }
                }
            }
        }

        public override void Exit()
        {
            enemy.SetAnimatorBoolParameter("IsThrowing");
            enemy.EnableNavMeshAgent(false);
        }

        private void ThrowBomb()
        {
            Vector3 targetPos = enemy.Player.position;
            targetPos.y -= 1f;
            Vector3 startPos = enemy.transform.position;
            startPos.y += 2f;

            Vector3 toTarget = targetPos - startPos;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;

            float angleRad = launchAngle * Mathf.Deg2Rad;
            float gravity = Physics.gravity.y;

            float initialVelocity = Mathf.Sqrt(distance * -gravity / Mathf.Sin(2 * angleRad));

            Vector3 velocity = initialVelocity * Mathf.Cos(angleRad) * toTarget.normalized;
            velocity.y = initialVelocity * Mathf.Sin(angleRad);

            GameObject bomb = GameObject.Instantiate(enemy.BombPrefab, startPos, Quaternion.identity);
            if (bomb.TryGetComponent<EnemyBomb>(out var enemyBombScript))
            {
                enemyBombScript.SetLinearVelocity(velocity);
            }
        }
    }
}
