using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_PieNamite
{
    public class LongJumpState : State<PieNamite>
    {
        private readonly float timeToAttack = 1f;
        private float timer = 0f;

        public LongJumpState(PieNamite enemy, StateMachine<PieNamite> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
            LongJump();
        }

        public override void Update()
        {
            Timer();
        }

        public override void Exit()
        {

        }

        private void LongJump()
        {
            Vector3 direction = (enemy.Player.transform.position - enemy.transform.position).normalized;

            if (enemy.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.AddForce((direction + Vector3.up) * enemy.LongJumpForce, ForceMode.VelocityChange);
            }
        }

        private void Timer()
        {
            timer += Time.deltaTime;

            if (timer >= timeToAttack)
            {
                stateMachine.ChangeState(enemy.ExplosiveAttackState);
            }
        }
    }
}
