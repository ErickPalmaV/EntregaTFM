using _scripts.Systems;
using Unity.VisualScripting;
using UnityEngine;

namespace _scripts.Debuffs
{
    public class DotDebuff : Debuff
    {
        private float timer = 0f;
        private int damageTicks = 0;
        private IDamageable damageInterface;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            StartCoroutine(RemoveAfterDelay());
            damageInterface = gameObject.GetComponent<IDamageable>();
        }

        // Update is called once per frame
        void Update()
        {
            timer += Time.deltaTime;

            if (timer >= debuffType.dotTickRate && damageTicks < debuffType.dotDamageTicks && damageInterface != null)
            {
                damageInterface.TakeDamage(debuffType.dotDamage);
                timer = 0f; // Reset the timer
                damageTicks++;
            }
        }
    }
}