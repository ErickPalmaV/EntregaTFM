using FiniteStateMachine;
using FSM_Cowbomb;
using UnityEngine;

namespace Enemy
{
    public class Cowbomb : EnemyBase
    {
        [Header("Configurar estado: Atacar")]
        [SerializeField] private float playerDetectionDistance;
        [SerializeField] private float timeBetweenAttacks;

        [Header("Configurar estado: Embestida Enloquecida")]
        [SerializeField] private float rammingSpeed;

        [Header("Configurar estado: Perseguir")]
        [SerializeField] private float timeToCrazyCharge;
        [SerializeField] private float distanceToCrazyCharge;

        public float TimeBetweenAttacks { get => timeBetweenAttacks; }
        public float RammingSpeed { get => rammingSpeed; }
        public float TimeToCrazyCharge { get => timeToCrazyCharge; }

        // Maquina de estados
        public StateMachine<Cowbomb> StateMachine { get; private set; }
        public ChaseState ChaseState { get; private set; }
        public AttackState AttackState { get; private set; }
        public CrazyChargeState CrazyChargeState { get; private set; }
        public DefeatedState DefeatedState { get; private set; }

        private void Awake()
        {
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

        private void OnDrawGizmos()
        {
            if (Player != null)
            {
                Vector3 direction = (Player.transform.position - transform.position).normalized;
                Vector3 endPoint = transform.position + direction * maxDistanceToPlayer;
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(transform.position, endPoint);
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, playerDetectionDistance);

            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, distanceToCrazyCharge);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxDistanceToPlayer);
        }

        public bool CanSeePlayer()
        {
            return Vector3.Distance(transform.position, player.position) < playerDetectionDistance;
        }

        public bool CanAttackPlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < maxDistanceToPlayer;
        }

        public bool CanCrazyChargePlayer()
        {
            return Vector3.Distance(transform.position, Player.position) < distanceToCrazyCharge;
        }
    }
}
