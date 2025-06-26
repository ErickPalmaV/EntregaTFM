using UnityEngine;

namespace _scripts.Weapons
{
    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "Weapon/New Projectile")]
    public class ProjectileData : ScriptableObject
    {
        [Header("Identification")]
        [Tooltip("Name for editor identification or debugging purposes.")]
        public string projectileName = "DefaultProjectile";

        [Header("Core Stats")]
        [Tooltip("Base damage inflicted by the projectile upon hitting a damageable target.")] // Based on GDD "Daño base" [cite: 90]
        public float damage = 1f;
        [Tooltip("Travel speed of the projectile in meters per second (m/s). Not directly applicable to area attacks like Spraygun.")] // Based on GDD "Velocidad" [cite: 90]
        public float speed = 50f;
        [Tooltip("Lifetime of the projectile in seconds before it disappears if it doesn't hit anything. Not directly applicable to area attacks.")] // Based on GDD "Tiempo de Vida" [cite: 90]
        public float lifetime = 3f;
        [Tooltip("Maximum travel distance of the projectile in meters. For Spraygun-like weapons, this defines the attack range/cone length.")] // Based on GDD "Distancia" [cite: 90]
        public float range = 100f;

        [Header("Visuals & Prefab")]
        [Tooltip("The GameObject prefab that represents the projectile visually and handles its logic (movement, collision).")]
        public GameObject projectilePrefab;
        [Tooltip("Visual effect prefab to instantiate when the projectile impacts any surface (wall, enemy, etc.).")]
        public GameObject impactEffectPrefab;

        [Header("Audio")]
        [Tooltip("Sound played when the projectile hits a damageable target (e.g., an enemy).")]
        public AudioClip hitDamageableSound;
        [Tooltip("Sound played when the projectile hits a non-damageable part of the environment (e.g., a wall).")]
        public AudioClip hitEnvironmentSound;

        [Header("Impact Behaviour")]
        [Tooltip("If true, the projectile will explode upon impact. Relevant for Revólver's exploding ink bullets.")] // Inspired by GDD for Revolver [cite: 78]
        public bool explodesOnImpact = false;
        [Tooltip("Radius of the explosion in meters, if explodesOnImpact is true.")]
        public float explosionRadius = 1f;
        [Tooltip("Damage dealt by the explosion. This can be in addition to direct impact damage, or the sole source of damage if direct damage is set to 0 for an explosive projectile.")]
        public float explosionDamage = 0f;
        [Tooltip("If true, the projectile is destroyed after its first impact. Set to false to allow for piercing projectiles (piercing logic would be handled elsewhere).")]
        public bool destroyOnHit = true;
        // Consider adding piercingCount if you plan for base projectiles to pierce multiple enemies.
        // public int pierceCount = 0; // Example: 0 for no pierce, 1 for piercing one enemy, etc.
    }
}
