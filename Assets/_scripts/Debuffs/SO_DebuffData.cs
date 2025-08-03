using UnityEngine;

namespace _scripts.Debuffs
{
    public enum DebuffType
    {
        Dot,
        Slow,
        Stun
    }

    [CreateAssetMenu(fileName = "SO_DebuffData", menuName = "Scriptable Objects/SO_DebuffData")]
    public class SO_DebuffData : ScriptableObject
    {
        [Header("Identification")] 
        [Tooltip("Name for editor identification or debugging purposes.")]
        public string debuffName;
        [Tooltip("Description of the debuff to be displayed in the UI.")]
        public string debuffDescription;
        [Tooltip("Icon for the debuff for HUD.")]
        public Sprite debuffIcon;
        [Tooltip("Type of debuff, as defined in the DebuffType enum.")]
        public DebuffType debuffType;

        [Header("Core Stats")] 
        [Tooltip("Total duration for the Debuff. (-1 is permanent).")]
        public float debuffDuration;
        
        [Header("Special Stats")]
        [Tooltip("Dot damage instance.")]
        public int dotDamage = 5;
        [Tooltip("Time between damage ticks in Dot.")]
        public float dotTickRate = 1f;
        [Tooltip("Amount of damage ticks in Dot.")]
        public int dotDamageTicks = 5;
    }
}