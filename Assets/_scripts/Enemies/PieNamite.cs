using FiniteStateMachine;
using FSM_PieNamite;
using UnityEngine;

namespace Enemy
{
    public class PieNamite : EnemyBase
    {
        [Header("Configurar estado: Ataque Explosivo")]
        [SerializeField] private float explosionRadius;
        [SerializeField] private float explosionDamage;

        [Header("Configurar estado: Salto Largo")]
        [SerializeField] private float longJumpForce;

        // Maquina de estados
        public StateMachine<PieNamite> StateMachine { get; private set; }
        public ChaseState ChaseState { get; private set; }
        public LongJumpState LongJumpState { get; private set; }
        public ExplosiveAttackState ExplosiveAttackState { get; private set; }
        public DefeatedState DefeatedState { get; private set; }

        // Variables
        public float LongJumpForce { get => longJumpForce; }
        public float ExplosionRadius { get => explosionRadius; }
        public float ExplosionDamage { get => explosionDamage; }

        private void Awake()
        {
            StateMachine = new StateMachine<PieNamite>();
            ChaseState = new ChaseState(this, StateMachine);
            LongJumpState = new LongJumpState(this, StateMachine);
            ExplosiveAttackState = new ExplosiveAttackState(this, StateMachine);
            DefeatedState = new DefeatedState(this, StateMachine);
        }

        private void Start()
        {
            StateMachine.Initialize(ChaseState);
        }

        private void Update()
        {
            StateMachine.Update();
        }

        private void OnDrawGizmos()
        {
            if (Player != null)
            {
                Gizmos.color = Color.yellow;
                Vector3 direction = (Player.transform.position - transform.position).normalized;
                Vector3 endPoint = transform.position + direction * maxDistanceToPlayer;
                Gizmos.DrawLine(transform.position, endPoint);
            }

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }

        public bool CanAttackPlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < maxDistanceToPlayer;
        }
    }
}
