using FiniteStateMachine;
using FSM_ToonTerror;
using UnityEngine;

namespace Enemy
{
    public class ToonTerror : EnemyBase
    {
        [Header("Configurar estado: Atacar")]
        [SerializeField] private float playerDetectionDistance;
        [SerializeField] private float timeBetweenAttacks;
        [SerializeField] private int numberOfAttacks;
        [SerializeField] private float distanceToRunAway;
        [SerializeField] private float timeToThrowBombs;

        [Header("Configurar estado: Huir")]
        [SerializeField] private float runAwaySpeed;

        [Header("Configurar estado: Lanzar Bombas")]
        [SerializeField] private Transform targetPositionToThrowBombs;
        [SerializeField] private GameObject bombPrefab;
        [SerializeField] private float timeBetweenThrowBombs;
        [SerializeField] private int bombsToThrow;

        [Header("Configurar estado: Lanzar Bombas")]
        [SerializeField] private GameObject minePrefab;
        [SerializeField] private int minesToThrow;

        // TO DO : Ajuste de variables al estar en la fase 2

        // Maquina de estados
        public StateMachine<ToonTerror> StateMachine { get; private set; }
        public AttackState AttackState { get; private set; }
        public RunAwayState RunAwayState { get; private set; }
        public ThrowBombsState ThrowBombsState { get; private set; }
        public DetonateBombState DetonateBombState { get; private set; }
        public ThrowMinesState ThrowMinesState { get; private set; }
        public DefeatedState DefeatedState { get; private set; }

        // Variables
        public float TimeBetweenAttacks { get => timeBetweenAttacks; }
        public int NumberOfAttacks { get => numberOfAttacks; }
        public float RunAwaySpeed { get => runAwaySpeed; }
        public float TimeToThrowBombs { get => timeToThrowBombs; }
        public Transform TargetPositionToThrowBombs { get => targetPositionToThrowBombs; }
        public GameObject BombPrefab { get => bombPrefab; }
        public float TimeBetweenThrowBombs { get => timeBetweenThrowBombs; }
        public int BombsToThrow { get => bombsToThrow; }
        public GameObject MinePrefab { get => minePrefab; }
        public int MinesToThrow { get => minesToThrow; }

        private void Awake()
        {
            StateMachine = new StateMachine<ToonTerror>();
            AttackState = new AttackState(this, StateMachine);
            RunAwayState = new RunAwayState(this, StateMachine);
            ThrowBombsState = new ThrowBombsState(this, StateMachine);
            DetonateBombState = new DetonateBombState(this, StateMachine);
            ThrowMinesState = new ThrowMinesState(this, StateMachine);
            DefeatedState = new DefeatedState(this, StateMachine);
        }

        private void Start()
        {
            StateMachine.Initialize(AttackState);
        }

        private void Update()
        {
            StateMachine.Update();
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, distanceToRunAway);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, playerDetectionDistance);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxDistanceToPlayer);
        }

        public bool CanSeePlayer()
        {
            return Vector3.Distance(transform.position, player.transform.position) < playerDetectionDistance;
        }

        public bool CanAttackPlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < maxDistanceToPlayer;
        }

        public bool CanRunAway()
        {
            return Vector3.Distance(transform.position, Player.position) < distanceToRunAway;
        }
    }
}
