using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class ThrowMinesState : State<ToonTerror>
    {
        private int minesThrown;
        private float throwTimer = 0f;
        private readonly float launchAngle = 45f;

        public ThrowMinesState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            minesThrown = 0;
            throwTimer = 0f;
            enemy.RotateToPlayer();
        }

        public override void Update()
        {
            Explosion();
        }

        public override void Exit()
        {

        }

        private void Explosion()
        {
            throwTimer += Time.deltaTime;
            if (throwTimer >= 0.5f)
            {
                if (minesThrown < enemy.MinesToThrow)
                {
                    ThrowMine();
                    minesThrown++;
                    throwTimer = 0f;
                }
                else
                {
                    stateMachine.ChangeState(enemy.ChaseState);
                }
            }
        }
        private void ThrowMine()
        {
            Vector3 targetPos = enemy.GetRandomPositionInRectangularArea();
            Vector3 startPos = enemy.transform.position;
            startPos.y += 1f;

            Vector3 toTarget = targetPos - startPos;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;

            float angleRad = launchAngle * Mathf.Deg2Rad;
            float gravity = Physics.gravity.y;

            float initialVelocity = Mathf.Sqrt(distance * -gravity / Mathf.Sin(2 * angleRad));

            Vector3 velocity = initialVelocity * Mathf.Cos(angleRad) * toTarget.normalized;
            velocity.y = initialVelocity * Mathf.Sin(angleRad);

            GameObject mine = GameObject.Instantiate(enemy.MinePrefab, startPos, Quaternion.identity);
            mine.transform.localScale = Vector3.one * 5f;
            mine.AddComponent<Rigidbody>();
            if (mine.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = velocity;
            }
        }
    }
}
