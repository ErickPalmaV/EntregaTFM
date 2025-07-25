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
            StateMachine = new StateMachine<Cowbomb>();
            ChaseState = new ChaseState(this, StateMachine);
            AttackState = new AttackState(this, StateMachine);
            CrazyChargeState = new CrazyChargeState(this, StateMachine);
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
            return Vector3.Distance(transform.position, Player.position) < navMeshAgent.stoppingDistance;
        }

        public bool CanCrazyChargePlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < distanceToCrazyCharge;
        }
    }
}
