using FiniteStateMachine;
using FSM_ToonTerrorAnt;
using UnityEngine;

namespace Enemy
{
    public class ToonTerrorAnt : EnemyBase
    {
        [Header("Configurar estado: Atacar")]
        [SerializeField] private float playerDetectionDistance;

        [Header("Configurar estado: Deambular")]
        [SerializeField] private float walkingSpeed;
        [SerializeField] private float radiusOfMovement;
        [SerializeField] private float timeToPlantMine;

        [Header("Configurar estado: Plantar Mina")]
        [SerializeField] private GameObject curseCake;

        // Maquina de estados
        public StateMachine<ToonTerrorAnt> StateMachine { get; private set; }
        public WanderState WanderState { get; private set; }
        public PlantMineState PlantMineState { get; private set; }
        public AttackState AttackState { get; private set; }
        public DefeatedState DefeatedState { get; private set; }

        // Variables
        public float WalkingSpeed { get => walkingSpeed; }
        public float RadiusOfMovement { get => radiusOfMovement; }
        public float TimeToPlantMine { get => timeToPlantMine; }
        public GameObject CurseCake { get => curseCake; }

        private void Awake()
        {
            StateMachine = new StateMachine<ToonTerrorAnt>();
            WanderState = new WanderState(this, StateMachine);
            PlantMineState = new PlantMineState(this, StateMachine);
            AttackState = new AttackState(this, StateMachine);
            DefeatedState = new DefeatedState(this, StateMachine);
        }

        private void Start()
        {
            StateMachine.Initialize(WanderState);
        }

        private void Update()
        {
            StateMachine.Update();
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, radiusOfMovement);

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
    }
}
