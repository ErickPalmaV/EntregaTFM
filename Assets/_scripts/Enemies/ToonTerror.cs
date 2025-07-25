using FiniteStateMachine;
using FSM_ToonTerror;
using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    public class ToonTerror : EnemyBase
    {
        [Header("Configurar estado: Atacar")]
        [SerializeField] private float playerDetectionDistance;
        [SerializeField] private float distanceToRunAway;
        [SerializeField] private float timeToThrowBombs;
        [SerializeField] private float rotationSpeed;

        [Header("Configurar estado: Huir")]
        [SerializeField] private float runAwaySpeed;

        [Header("Configurar estado: Lanzar Bombas")]
        [SerializeField] private Transform targetPositionToThrowBombs;
        [SerializeField] private GameObject bombPrefab;
        [SerializeField] private float timeBetweenThrowBombs;
        [SerializeField] private float fastestSpeed;
        [SerializeField] private int bombsToThrow;

        [Header("Configurar estado: Lanzar Bombas")]
        [SerializeField] private GameObject minePrefab;
        [SerializeField] private int minesToThrow;

        // TO DO : Ajuste de variables al estar en la fase 2

        // Maquina de estados
        public StateMachine<ToonTerror> StateMachine { get; private set; }
        public ChaseState ChaseState { get; private set; }
        public AttackState AttackState { get; private set; }
        public RunAwayState RunAwayState { get; private set; }
        public ThrowBombsState ThrowBombsState { get; private set; }
        public DetonateBombState DetonateBombState { get; private set; }
        public ThrowMinesState ThrowMinesState { get; private set; }
        public DefeatedState DefeatedState { get; private set; }

        // Variables
        public float RunAwaySpeed { get => runAwaySpeed; }
        public float TimeToThrowBombs { get => timeToThrowBombs; }
        public Transform TargetPositionToThrowBombs { get => targetPositionToThrowBombs; }
        public GameObject BombPrefab { get => bombPrefab; }
        public float TimeBetweenThrowBombs { get => timeBetweenThrowBombs; }
        public int BombsToThrow { get => bombsToThrow; }
        public GameObject MinePrefab { get => minePrefab; }
        public int MinesToThrow { get => minesToThrow; }
        public float FastestSpeed { get => fastestSpeed; }
        public float ThrowBombsTimer { get; set; }

        private void Awake()
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
            ThrowBombsTimer = 0f;

            StateMachine = new StateMachine<ToonTerror>();
            ChaseState = new ChaseState(this, StateMachine);
            AttackState = new AttackState(this, StateMachine);
            RunAwayState = new RunAwayState(this, StateMachine);
            ThrowBombsState = new ThrowBombsState(this, StateMachine);
            DetonateBombState = new DetonateBombState(this, StateMachine);
            ThrowMinesState = new ThrowMinesState(this, StateMachine);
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
            return Vector3.Distance(transform.position, player.transform.position) < playerDetectionDistance;
        }

        public bool CanAttackPlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < navMeshAgent.stoppingDistance;
        }

        public bool CanRunAway()
        {
            return Vector3.Distance(transform.position, Player.position) < distanceToRunAway;
        }
    }
}
