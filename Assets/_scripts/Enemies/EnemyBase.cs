using UnityEngine;

namespace Enemy
{
    public abstract class EnemyBase : MonoBehaviour
    {
        [Header("Configuración general del enemigo")]
        [SerializeField] protected Transform player;
        [SerializeField] protected float movementSpeed;
        [SerializeField] protected float maxDistanceToPlayer;
        [SerializeField] protected int currentPhase = 1;

        // Propiedades accesibles desde fuera de la clase
        public Transform Player { get => player; }
        public float MovementSpeed { get => movementSpeed; }
        public int CurrentPhase { get => currentPhase; }
    }
}
