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
        [SerializeField] protected Weapon weapon;
        [SerializeField] protected SO_EnemyData EnemyData;
        [SerializeField] protected Animator animator;

        protected Transform player;
        protected NavMeshAgent navMeshAgent;
        protected int currentPhase = 1;

        private int _currentHealth;

        // Propiedades accesibles desde fuera de la clase
        public Transform Player => player;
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
            if (weapon != null)
            {
                weapon.SetPool(GameObject.FindAnyObjectByType<ProjectilePool>());
            }
            player = EnemyData.gameManager.GetPlayerPosition();
        }

        protected virtual void Awake()
        {
            _currentHealth = EnemyData.maxHealth;
        }

        public void Dead()
        {
            if (animator != null)
            {
                animator.SetBool("IsDead", true);
            }

            float dropRoll = UnityEngine.Random.Range(0f, 1f);
            if (EnemyData.dropItems.Length > 0 && dropRoll < EnemyData.dropChance)
            {
                int randomIndex = UnityEngine.Random.Range(0, EnemyData.dropItems.Length);
                int amountItems = UnityEngine.Random.Range(EnemyData.minItems, EnemyData.maxItems + 1);

                for (int i = 0; i < amountItems; i++)
                {
                    Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * EnemyData.radioDrop;
                    Vector3 posicionDrop = new Vector3(
                        transform.position.x + randomCircle.x,
                        transform.position.y,
                        transform.position.z + randomCircle.y
                    );

                    Instantiate(EnemyData.dropItems[randomIndex], posicionDrop, Quaternion.identity);

                    if (EnemyData.differentItems)
                    {
                        randomIndex = UnityEngine.Random.Range(0, EnemyData.dropItems.Length);
                    }
                }
            }

            Destroy(gameObject);
        }
       
        public void TakeDamage(int damage)
        {
            if (animator != null)
            {
                animator.SetTrigger("Damaged");
            }
            OnDamaged?.Invoke(damage);
        }

        public void TakeHeal(int heal)
        {
            OnHealed?.Invoke(heal);
        }
    }
}
