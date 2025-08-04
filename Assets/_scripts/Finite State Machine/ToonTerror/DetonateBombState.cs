using _scripts.Systems;
using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class DetonateBombState : State<ToonTerror>
    {
        public DetonateBombState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            Explosion();
            stateMachine.ChangeState(enemy.RunAwayState);
        }

        public override void Update()
        {

        }

        public override void Exit()
        {

        }

        private void Explosion()
        {
            Collider[] hitColliders = Physics.OverlapSphere(enemy.transform.position, enemy.ExplosionRadius);
            foreach (var hit in hitColliders)
            {
                if (hit.CompareTag("Player") && hit.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.TakeDamage(enemy.ExplosionDamage);
                }
            }
        }
    }
}
