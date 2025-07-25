using System;
using _scripts.Weapons;
using UnityEngine;
using UnityEngine.AI;
using _scripts.Systems;

namespace Enemy
{
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        [Header("Configuracion general del enemigo")]
        [SerializeField] protected Transform player;
        [SerializeField] protected Weapon weapon;
        [SerializeField] protected SO_EnemyData EnemyData;
        protected NavMeshAgent navMeshAgent;
        protected int currentPhase = 1;
        [SerializeField] private int _currentHealth;
        [SerializeField] protected SO_GameManager gameManager;

        // Propiedades accesibles desde fuera de la clase
        public Transform Player => player;
        public int CurrentPhase => currentPhase;
        public int MaxHealth => EnemyData.maxHealth;
        public int CurrentHealth
        {
            get => _currentHealth;
            set => _currentHealth = value;
        }
        public bool IsInvincible { get; set;  }
        
        public event Action<int> OnDamaged;
        public event Action<int> OnHealed;
        public event Action OnRevived;

        protected void OnEnable()
        {
            weapon.SetPool(GameObject.FindAnyObjectByType<ProjectilePool>());
            player = gameManager.GetPlayerPosition();
        }

        protected virtual void Awake()
        {
            _currentHealth = EnemyData.maxHealth;
        }

        public void Dead()
        {
            Destroy(gameObject);
        }
       
        public void TakeDamage(int damage)
        {
            OnDamaged?.Invoke(damage);
        }

        public void TakeHeal(int heal)
        {
            OnHealed?.Invoke(heal);
        }
    }
}
