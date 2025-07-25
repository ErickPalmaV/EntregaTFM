using UnityEngine;

namespace Enemy
{
    [CreateAssetMenu(fileName = "SO_EnemyData", menuName = "Enemy/EnemyData", order = 1)]
    public class SO_EnemyData: ScriptableObject
    {
        [Header("Health")]
        public int maxHealth = 100;
        [Header("Movement")]
        public float movementSpeed = 10f;
        
        
    }
}