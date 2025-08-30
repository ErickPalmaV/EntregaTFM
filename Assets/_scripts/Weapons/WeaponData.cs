using UnityEngine;

namespace _scripts.Weapons
{
    public enum WeaponType
    {
        ShortGun,    
        Shotgun,     
        Rifle,
        MachineGun,  
        SprayGun     
    }

    public enum FiringMode
    {
        SemiAutomatic,
        Automatic
    }
    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "Weapon/New Weapon")]
    public class WeaponData : ScriptableObject
    {
        [Header("Display Information")]
        [Tooltip("Name of the weapon to be displayed in the UI, e.g., 'Ink Revolver'.")]
        public string weaponName = "Default Weapon";
        [TextArea(3, 5)]
        [Tooltip("Description of the weapon to be displayed in the UI.")]
        public string weaponDescription = "Default weapon description.";
        [Tooltip("Icon for the weapon for inventory, HUD, etc.")]
        public Sprite weaponIcon;
        [Tooltip("Type of weapon, as defined in the WeaponType enum.")]
        public WeaponType weaponType = WeaponType.ShortGun;

        [Header("Base Firing Mechanics")]
        [Tooltip("Firing mode: SemiAutomatic or Automatic.")]
        public FiringMode firingMode = FiringMode.SemiAutomatic;
        [Tooltip("Rate of fire in 'shots per second'. For Spraygun, this would be 'damage ticks per second'.")]
        public float fireRate = 1f;
        [Tooltip("Number of projectiles fired per shot.")]
        public int projectilesPerShot = 1;
        [Tooltip("Minimum spread percentage for projectiles. E.g., 2 for 2%.")]
        public float spreadPercentageMin = 0f;
        [Tooltip("Maximum spread percentage for projectiles. E.g., 3 for 3%.")]
        public float spreadPercentageMax = 0f;
        [Tooltip("Maximum deviation angle for projectiles in degrees. E.g., 5 for 5 degrees. Should be 0 for Spraygun ('No spread').")]
        public float maxSpreadAngle = 0f;
        [Tooltip("True if the weapon fires in bursts (e.g., Ink Rifle).")]
        public bool isBurstFire = false;
        [Tooltip("Number of projectiles in a burst if isBurstFire is true.")]
        public int burstProjectileCount = 3;

        [Header("Ammunition & Capacity")]
        [Tooltip("Weapon's magazine capacity. A value like -1 can be interpreted as infinite ammo.")]
        public int ammoCapacity = 30;
        [Tooltip("Reload time in seconds. A value of 0 might mean the weapon doesn't reload.")]
        public float reloadTime = 1f;
        [Tooltip("Amount of ammunition consumed per shot or damage tick.")]
        public int ammoConsumedPerShot = 1;

        [Header("Default Projectile")]
        [Tooltip("ScriptableObject defining the base projectile/ammunition this weapon uses by default.")]
        public ProjectileData defaultProjectileData; // This is the main change!

        [Header("Visual & Audio Effects")]
        [Tooltip("Prefab for the muzzle flash effect when firing.")]
        public GameObject muzzleFlashPrefab;
        [Tooltip("Generic visual effect prefab for when a projectile impacts a surface. Specific projectile may override this.")]
        public GameObject genericImpactEffectPrefab;
        [Tooltip("Sound played when the weapon is fired.")]
        public AudioClip fireSound;
        [Tooltip("Sound played when the weapon is reloading.")]
        public AudioClip reloadSound;
        [Tooltip("Sound played when trying to fire with an empty magazine.")]
        public AudioClip emptyClipSound;
        // Projectile-specific hit sounds should now be part of ProjectileData.

        [Header("Unique Weapon Behaviours")]
        // Ink Chaingun Specific Fields
        [Tooltip("Flag to identify the Ink Chaingun and enable its special firing logic (ramping fire rate).")]
        public bool isChaingun = false;
        [Tooltip("For Chaingun: MINIMUM time between shots at the start of the ramp-up (e.g., 2 seconds).")]
        public float chaingunMinTimeBetweenShotsRamp = 2f;
        [Tooltip("For Chaingun: MAXIMUM time between shots at the end of the ramp-up (e.g., 0.12 seconds).")]
        public float chaingunMaxTimeBetweenShotsRamp = 0.12f;
        [Tooltip("For Chaingun: Time in seconds it takes to reach the maximum fire rate.")]
        public float chaingunRampUpTime = 1f;
        [Tooltip("For Chaingun: Player movement speed modifier while firing (e.g., 0.7 for a 30% reduction). 1f means no change.")]
        public float chaingunMovementSpeedModifier = 1f;
        [Tooltip("For Chaingun: True if the player cannot use the 'dash' ability while firing this weapon.")]
        public bool chaingunPreventsDash = false;

        // Spraygun Specific Fields
        [Tooltip("Flag to identify the Spraygun and enable its area-of-effect damage logic.")]
        public bool isSpraygun = false;
        // The 'fireRate' field can be used for the Spraygun's damage tick frequency.
        [Tooltip("For Spraygun: Angle of the damage cone in degrees.")]
        public float sprayConeAngle = 90f;
        // The 'projectileRange' from the 'defaultProjectileData' will define the Spraygun's cone distance.
        [Tooltip("For Spraygun: Player movement speed modifier while firing (e.g., 0.7). 1f means no change.")]
        public float sprayMovementSpeedModifier = 1f;
        [Tooltip("For Spraygun: True if the player cannot use the 'dash' ability while firing this weapon.")]
        public bool sprayPreventsDash = false;

        [Header("Upgrade System Link")]
        [Tooltip("Reference to the ScriptableObject defining the upgrade tree for this weapon type. Replace 'ScriptableObject' with your specific data type if available (e.g., UpgradeTreeData).")]
        public ScriptableObject upgradeTreeDefinition;
        
        [Header("Meta")]
        [Tooltip("Start local position for the weapon")]
        public Vector3 startLocalPosition;

        public float FireRate { get => fireRate; set => fireRate = value; }
        public int ProjectilesPerShot { get => projectilesPerShot; set => projectilesPerShot = value; }
        public float SpreadPercentageMin { get => spreadPercentageMin; set => spreadPercentageMin = value; }
        public float SpreadPercentageMax { get => spreadPercentageMax; set => spreadPercentageMax = value; }
        public float MaxSpreadAngle { get => maxSpreadAngle; set => maxSpreadAngle = value; }
        public bool IsBurstFire { get => isBurstFire; set => isBurstFire = value; }
        public int BurstProjectileCount { get => burstProjectileCount; set => burstProjectileCount = value; }
        public int AmmoCapacity { get => ammoCapacity; set => ammoCapacity = value; }
    }
}
