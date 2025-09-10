using _scripts.Systems;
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
            Object.Instantiate(enemy.ExplosionFX, new Vector3(enemy.transform.position.x, 1, enemy.transform.position.z), Quaternion.identity);
            SoundManager.Instance.PlayExplosionSound();
            Collider[] hitColliders = Physics.OverlapSphere(enemy.transform.position, enemy.ExplosionRadius);
            foreach (var hit in hitColliders)
            {
                if (hit.CompareTag("Player") && hit.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.TakeDamage(enemy.ExplosionDamage);
                }
            }

            stateMachine.ChangeState(enemy.DefeatedState);
        }
    }
}
