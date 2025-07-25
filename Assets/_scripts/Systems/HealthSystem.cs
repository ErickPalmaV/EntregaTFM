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
            SystemMediator.OnHealed += SetHealth;
            SystemMediator.OnRevived += ResetHealth;
        }
        private void OnDisable()
        {
            SystemMediator.OnDamaged -= SetDamage;
            SystemMediator.OnHealed -= SetHealth;
            SystemMediator.OnRevived -= ResetHealth;
        }
        private void SetDamage(int damage)
        {
            Debug.Log(" Recibiendo daño: "+ damage);
            if(SystemMediator.IsInvincible)
                return;
            SystemMediator.CurrentHealth -= damage;
            if (SystemMediator.CurrentHealth <= 0)
            {
                SystemMediator.Dead();
            }
            Debug.Log(" Vida "+ SystemMediator.CurrentHealth );
        }
        private void SetHealth(int health)
        {
            SystemMediator.CurrentHealth += health;
            if (SystemMediator.CurrentHealth >= SystemMediator.MaxHealth)
            {
                SystemMediator.CurrentHealth = SystemMediator.MaxHealth;
            }
            Debug.Log(" Health healed: " + SystemMediator.CurrentHealth);
        }
        private void ResetHealth()
        {
            SystemMediator.CurrentHealth = SystemMediator.MaxHealth;
        }
    }
}
