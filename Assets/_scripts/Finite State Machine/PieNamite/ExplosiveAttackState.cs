using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_PieNamite
{
    public class ExplosiveAttackState : State<PieNamite>
    {
        public ExplosiveAttackState(PieNamite enemy, StateMachine<PieNamite> stateMachine) : base(enemy, stateMachine)
        {
        }

        public override void Enter()
        {
            Explode();
        }

        public override void Update()
        {
            
        }

        public override void Exit()
        {

        }

        private void Explode()
        {
            Collider[] hitColliders = Physics.OverlapSphere(enemy.transform.position, enemy.ExplosionRadius);
            foreach (var hit in hitColliders)
            {
                if (hit.CompareTag("Player"))
                {
                    Debug.Log("Ataque al jugador");
                }
            }

            stateMachine.ChangeState(enemy.DefeatedState);
        }
    }
}
