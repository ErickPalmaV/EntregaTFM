using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_PieNamite
{
    public class LongJumpState : State<PieNamite>
    {
        private readonly float timeToAttack = 1.5f;
        private float timer = 0f;

        public LongJumpState(PieNamite enemy, StateMachine<PieNamite> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
            enemy.SetAnimatorTriggerParameter("Attack");
            enemy.JumpToPlayer();
        }

        public override void Update()
        {
            timer += Time.deltaTime;

            if (timer >= timeToAttack)
            {
                stateMachine.ChangeState(enemy.ExplosiveAttackState);
            }
        }

        public override void Exit()
        {

        }
    }
}
