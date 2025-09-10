using _scripts.Systems;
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

        [Header("Configurar estado: Salto Largo")]
        [SerializeField] private float longJumpForce;
        
        [Header("Configurar estado: Salto Angle")]
        [SerializeField] private float longJumpAngle;

        [Header("Configurar FX: Explosión")]
        [SerializeField] private GameObject explosionFX;

        // Maquina de estados
        public StateMachine<PieNamite> StateMachine { get; private set; }
        public ChaseState ChaseState { get; private set; }
        public LongJumpState LongJumpState { get; private set; }
        public ExplosiveAttackState ExplosiveAttackState { get; private set; }
        public DefeatedState DefeatedState { get; private set; }

        // Variables
        public float ExplosionRadius { get => explosionRadius; }
        public int ExplosionDamage { get => EnemyData.collisionDamage; }
        public GameObject ExplosionFX { get => explosionFX; }
        private Rigidbody rb;

        protected override void Awake()
        {
            base.Awake();
            navMeshAgent = GetComponent<NavMeshAgent>();
            rb = GetComponent<Rigidbody>();

            StateMachine = new StateMachine<PieNamite>();
            ChaseState = new ChaseState(this, StateMachine);
            LongJumpState = new LongJumpState(this, StateMachine);
            ExplosiveAttackState = new ExplosiveAttackState(this, StateMachine);
            DefeatedState = new DefeatedState(this, StateMachine);

            InitAnimatorParameters();
        }

        private void Start()
        {
            StateMachine.Initialize(ChaseState);
            navMeshAgent.speed = EnemyData.movementSpeed;
        }

        private void Update()
        {
            StateMachine.Update();
        }

        public bool CanAttackPlayer()
        {
            return Vector3.Distance(transform.position, player.position) < EnemyData.stopDistance;
        }

        public bool HasLineOfSight()
        {
            if (!CanAttackPlayer())
            {
                return false;
            }

            Vector3 direccion = (player.position - transform.position).normalized;
            float distancia = Vector3.Distance(transform.position, player.position);

            if (Physics.Raycast(transform.position + Vector3.up, direccion, out RaycastHit hit, distancia, EnemyData.obstacleMask | EnemyData.playerMask))
            {
                if (((1 << hit.collider.gameObject.layer) & EnemyData.playerMask) != 0)
                {
                    return true;
                }
            }
            return false;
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

            if (rb)
            {
                rb.isKinematic = false;
                rb.linearVelocity = Vector3.zero;
                Vector3 jumpDir = direction + Vector3.up * longJumpAngle;
                rb.AddForce((jumpDir.normalized) * longJumpForce, ForceMode.VelocityChange);
            }
        }

        public void SetAnimatorBoolParameter(string parameter, bool value = false)
        {
            if (animator != null)
            {
                animator.SetBool(parameter, value);
            }
        }

        public void SetAnimatorTriggerParameter(string parameter)
        {
            if (animator != null)
            {
                animator.SetTrigger(parameter);
            }
        }

        private void InitAnimatorParameters()
        {
            SetAnimatorBoolParameter("IsDead");
        }
    }
}
