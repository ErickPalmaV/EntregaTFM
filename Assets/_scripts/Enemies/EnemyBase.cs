using _scripts.Weapons;
using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    public abstract class EnemyBase : MonoBehaviour
    {
        [Header("Configuración general del enemigo")]
        [SerializeField] protected Transform player;
        [SerializeField] protected Weapon weapon;

        protected NavMeshAgent navMeshAgent;
        protected int currentPhase = 1;

        // Propiedades accesibles desde fuera de la clase
        public Transform Player { get => player; }
        public int CurrentPhase { get => currentPhase; }
    }
}
