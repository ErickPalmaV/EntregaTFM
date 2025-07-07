using System;
using UnityEngine;
using System.Collections;
using _scritps.Systems;

namespace _scripts.Systems
{
    public class HealthSystem : Base<IDamageable>
    {
        private void OnEnable()
        {
            SystemMediator.OnDamaged += SetDamage;
            SystemMediator.OnDamaged += SetHealth;
            SystemMediator.OnRevived += ResetHealth;
        }

        private void OnDisable()
        {
            SystemMediator.OnDamaged -= SetDamage;
        }

        private void SetDamage(int damage)
        {
            if(SystemMediator.IsInvincible)
                return;
            SystemMediator.CurrentHealth -= damage;
            if (SystemMediator.CurrentHealth <= 0)
            {
                SystemMediator.Dead();
            }
        }
        
        private void SetHealth(int health)
        {
            SystemMediator.CurrentHealth += health;
            if (SystemMediator.CurrentHealth >= SystemMediator.MaxHealth)
            {
                SystemMediator.CurrentHealth = SystemMediator.MaxHealth;
            }
        }

        private void ResetHealth()
        {
            SystemMediator.CurrentHealth = SystemMediator.MaxHealth;
        }
        
    }
}
