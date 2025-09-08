using _scripts.Weapons;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    [CreateAssetMenu(fileName = "SO_EnemyData", menuName = "Enemy/EnemyData", order = 1)]
    public class SO_EnemyData: ScriptableObject
    {
        [Header("Health")]
        public int maxHealth = 100;
        [Header("Movement")]
        public float movementSpeed = 5f;
        [Header("StopDistance")]
        public float stopDistance = 10f;
        [Header("CollisionDamage")]
        public int collisionDamage = 10;
        [Header("LayerMasks")]
        public LayerMask obstacleMask;
        public LayerMask playerMask;
        [Header("Drops")]
        public int minItems = 0;
        public int maxItems = 3;
        public bool differentItems = false;
        public float radioDrop = 1.5f;
        public GameObject[] dropItems;
        public float dropChance = 0.15f;
        [Header("GameManager")]
        public SO_GameManager gameManager;
    }
}