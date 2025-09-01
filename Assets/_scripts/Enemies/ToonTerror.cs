using _scripts.Systems;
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
        [SerializeField] private float explosionRadius;

        [Header("Configurar estado: Lanzar Bombas")]
        [SerializeField] private Transform targetPositionToThrowBombs;
        [SerializeField] private GameObject bombPrefab;
        [SerializeField] private float timeBetweenThrowBombs;
        [SerializeField] private float fastestSpeed;
        [SerializeField] private int bombsToThrow;

        [Header("Configurar estado: Lanzar Minas")]
        [SerializeField] private GameObject minePrefab;
        [SerializeField] private Transform centerArea;
        [SerializeField] private float longArea;
        [SerializeField] private float widthArea;
        [SerializeField] private int minesToThrow;

        [Header("Parámetros potenciados en 2da fase")]
        [SerializeField] private float movementSpeed2;
        [SerializeField] private float timeToThrowBombs2;
        [SerializeField] private float timeBetweenThrowBombs2;
        [SerializeField] private float fastestSpeed2;
        [SerializeField] private float bombsToThrow2;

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
        public float ExplosionRadius { get => explosionRadius; }
        public int ExplosionDamage { get => EnemyData.collisionDamage; }
        public Transform TargetPositionToThrowBombs { get => targetPositionToThrowBombs; }
        public GameObject BombPrefab { get => bombPrefab; }
        public GameObject MinePrefab { get => minePrefab; }
        public int MinesToThrow { get => minesToThrow; }
        public float ThrowBombsTimer { get; set; }

        protected override void Awake()
        {
            base.Awake();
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

            InitAnimatorParameters();
        }

        private void Start()
        {
            StateMachine.Initialize(ChaseState);
            SetNavMeshSpeed(GetMovementSpeed());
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
            SetSetNavMeshDestination(player.transform.position);
        }

        public void SetSetNavMeshDestination(Vector3 destination)
        {
            navMeshAgent.destination = destination;
        }

        public void SetNavMeshSpeed(float value)
        {
            navMeshAgent.speed = value;
        }

        public bool NavMeshIsStopped()
        {
            if (!navMeshAgent.pathPending)
            {
                if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
                {
                    if (!navMeshAgent.hasPath || navMeshAgent.velocity.sqrMagnitude < 0.01f)
                    {
                        return true;
                    }
                }
            }
            return false;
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
            return Vector3.Distance(transform.position, Player.position) < EnemyData.stopDistance;
        }

        public bool CanRunAway()
        {
            return Vector3.Distance(transform.position, Player.position) < distanceToRunAway;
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

        public Vector3 GetRandomPositionInRectangularArea()
        {
            float offsetX = Random.Range(-widthArea / 2f, widthArea / 2f);
            float offsetZ = Random.Range(-longArea / 2f, longArea / 2f);

            return new Vector3(
                centerArea.position.x + offsetX,
                centerArea.position.y,
                centerArea.position.z + offsetZ
            );
        }

        public float GetMovementSpeed()
        {
            return currentPhase == 2 ? movementSpeed2 : EnemyData.movementSpeed;
        }

        public float GetTimeToThrowBombs()
        {
            return currentPhase == 2 ? timeToThrowBombs2 : timeToThrowBombs;
        }

        public float GetTimeBetweenThrowBombs()
        {
            return currentPhase == 2 ? timeBetweenThrowBombs2 : timeBetweenThrowBombs;
        }

        public float GetFastestSpeed()
        {
            return currentPhase == 2 ? fastestSpeed2 : fastestSpeed;
        }

        public float GetBombsToThrow()
        {
            return currentPhase == 2 ? bombsToThrow2 : bombsToThrow;
        }

        public bool EvaluatePhase(int phase)
        {
            return currentPhase == phase;
        }

        public void CheckEnemyHealth()
        {
            if (currentPhase == 1 && CurrentHealth < MaxHealth * 0.5)
            {
                currentPhase++;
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
            SetAnimatorBoolParameter("IsShooting");
            SetAnimatorBoolParameter("IsThrowing");
            SetAnimatorBoolParameter("IsDead");
        }
    }
}
