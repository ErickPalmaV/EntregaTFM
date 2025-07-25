using System;
using UnityEngine;

namespace _scripts.Systems
{
    public interface IDamageable
    {
        int MaxHealth { get; }
        int CurrentHealth { get; set; }
        bool IsInvincible { get; }
        void Dead();
        event Action<int> OnDamaged;
        event Action<int> OnHealed;
        event Action OnRevived;
        void TakeDamage(int damage);
        void TakeHeal(int heal);
    }
}
