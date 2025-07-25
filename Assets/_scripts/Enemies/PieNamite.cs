using FiniteStateMachine;
using FSM_PieNamite;
using UnityEngine;
using UnityEngine.AI;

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
            navMeshAgent = GetComponent<NavMeshAgent>();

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

        public bool CanAttackPlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < navMeshAgent.stoppingDistance;
        }

        public void MoveToPlayer()
        {
            MoveToPoint(player.transform.position);
        }

        public void MoveToPoint(Vector3 point)
        {
            navMeshAgent.destination = point;
        }

        public void JumpToPlayer()
        {
            navMeshAgent.enabled = false;
            Vector3 direction = (player.transform.position - transform.position).normalized;

            if (TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.AddForce((direction + Vector3.up) * longJumpForce, ForceMode.VelocityChange);
            }
        }
    }
}
