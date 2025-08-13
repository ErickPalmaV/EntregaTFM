using _scripts.Debuffs;
using UnityEngine;

namespace _scripts.Weapons
{
    public enum ExplosiveType
    {
        Basic,    
        Stun,     
        Incendiary,
        Poison,  
        Impact,
        Electric,
        Mine
    }
    
    [CreateAssetMenu(fileName = "SO_ExplosiveData", menuName = "Scriptable Objects/SO_ExplosiveData")]
    public class SO_ExplosiveData : ScriptableObject
    {
        [Header("Identification")]
        [Tooltip("Name for editor identification or debugging purposes.")]
        public string explosiveName = "DefaultExplosive";
        [Tooltip("Description of the explosive to be displayed in the UI.")]
        public string explosiveDescription = "Default explosive description.";
        [Tooltip("Icon for the explosive for inventory, HUD, etc.")]
        public Sprite explosiveIcon;
        [Tooltip("Color for the explosive for inventory, HUD, etc.")]
        public Color explosiveColor;
        [Tooltip("Type of explosive, as defined in the ExplosiveType enum.")]
        public ExplosiveType explosiveType = ExplosiveType.Basic;
        
        [Header("Core Stats")]
        [Tooltip("Base damage inflicted by the explosive upon hitting a damageable target.")] // Based on GDD "Daño" [cite: 132]
        public int damage = 15;
        [Tooltip("Force used to throw the explosive.")] // Based on GDD "Daño" [cite: 132]
        public float throwForce = 15f;
        [Tooltip("Base radius for the explosion.")] // Based on GDD "Radio de explosión" [cite: 132]
        public float explosionRadius = 15f;
        [Tooltip("Time until the explosive explodes after being thrown.")] // Based on GDD "Descripción" [cite: 132]
        public float explosionDelay = 3f;

        [Header("Store Attributes")] 
        [Tooltip("Creative essence cost to purchase the explosive for the store.")]
        public int cost = 250;
        
        [Header("Visual & Audio Effects")]
        [Tooltip("Prefab for the explosion effect.")]
        public GameObject explosionFXPrefab;
        [Tooltip("Sound played when the explosive explodes.")]
        public AudioClip explosionSound;

        [Header("Unique Explosive Type Behaviours")]
        [Tooltip("Debuff to be applied for things caught in the explosion.")]
        public SO_DebuffData debuff;

    }
}