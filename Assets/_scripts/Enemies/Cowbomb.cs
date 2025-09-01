using _scripts.Systems;
using FiniteStateMachine;
using FSM_Cowbomb;
using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    public class Cowbomb : EnemyBase
    {
        [Header("Configurar estado: Atacar")]
        [SerializeField] private float playerDetectionDistance;
        [SerializeField] private float rotationSpeed;

        [Header("Configurar estado: Embestida Enloquecida")]
        [SerializeField] private float rammingSpeed;

        [Header("Configurar estado: Perseguir")]
        [SerializeField] private float timeToCrazyCharge;
        [SerializeField] private float distanceToCrazyCharge;

        public float RammingSpeed { get => rammingSpeed; }
        public float TimeToCrazyCharge { get => timeToCrazyCharge; }

        private CapsuleCollider capsuleCollider;

        // Maquina de estados
        public StateMachine<Cowbomb> StateMachine { get; private set; }
        public ChaseState ChaseState { get; private set; }
        public AttackState AttackState { get; private set; }
        public CrazyChargeState CrazyChargeState { get; private set; }
        public DefeatedState DefeatedState { get; private set; }

        protected override void Awake()
        {  
            base.Awake();
            navMeshAgent = GetComponent<NavMeshAgent>();
            capsuleCollider = GetComponent<CapsuleCollider>();
            StateMachine = new StateMachine<Cowbomb>();
            ChaseState = new ChaseState(this, StateMachine);
            AttackState = new AttackState(this, StateMachine);
            CrazyChargeState = new CrazyChargeState(this, StateMachine);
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

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(EnemyData.collisionDamage);
            }
        }

        public void EneableTriggerCollision(bool value)
        {
            capsuleCollider.isTrigger = value;
        }

        public void EnableNavMeshAgent(bool value)
        {
            navMeshAgent.enabled = value;
        }

        public void MoveToPlayer()
        {
            navMeshAgent.destination = player.transform.position;
        }

        public void RotateToPlayer()
        {
            RotateTowardsMovement((player.transform.position - transform.position).normalized);
        }

        public void RotateTowardsMovement(Vector3 direction)
        {
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }

        public void AttackWithWeapon()
        {
            if (weapon != null)
            {
                weapon.Shoot();
            }
        }

        public bool CanSeePlayer()
        {
            return Vector3.Distance(transform.position, player.position) < playerDetectionDistance;
        }

        public bool CanAttackPlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < EnemyData.stopDistance;
        }

        public bool CanCrazyChargePlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < distanceToCrazyCharge;
        }

        public bool HasLineOfSight()
        {
            if (!CanAttackPlayer())
            {
                return false;
            }

            Vector3 direccion = (player.position - transform.position).normalized;
            float distancia = Vector3.Distance(transform.position, player.position);

            if (Physics.Raycast(transform.position, direccion, out RaycastHit hit, distancia, EnemyData.obstacleMask | EnemyData.playerMask))
            {
                if (((1 << hit.collider.gameObject.layer) & EnemyData.playerMask) != 0)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CheckCollisionWithWall(Vector3 chargeDirection)
        {
            return Physics.Raycast(transform.position, chargeDirection, 0.5f, EnemyData.obstacleMask);
        }

        public void SetAnimatorBoolParameter(string parameter, bool value = false)
        {
            if (animator != null)
            {
                animator.SetBool(parameter, value);
            }
        }

        private void InitAnimatorParameters()
        {
            SetAnimatorBoolParameter("IsShooting");
            SetAnimatorBoolParameter("IsAngry");
            SetAnimatorBoolParameter("IsDead");
        }
    }
}
