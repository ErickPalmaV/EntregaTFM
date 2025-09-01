using _scripts.Systems;
using _scripts.Weapons;
using System;
using UnityEngine;

namespace _scripts.Interactables
{
    public class Breakable : MonoBehaviour, IDamageable
    {
        [SerializeField] private bool isBreakable = false;
        [SerializeField]
        private int _health;
        
        public event Action<int> OnDamaged;
        public event Action<int> OnHealed;
        public event Action OnRevived;

        public int MaxHealth => _health;

        public int CurrentHealth { get => _health; set => _health = value; }

        public bool IsInvincible => throw new NotImplementedException();

        private void Awake()
        {
            if (!isBreakable)
            {
                return;
            }
            GetComponentInChildren<Renderer>().material.color = Color.red;
        }
      
        public void Dead()
        {
            Destroy(this.gameObject);
        }

        public void TakeDamage(int damage)
        {
            if ((damage >= _health) && isBreakable)
            {
                Dead();
            }
        }

        public void TakeHeal(int heal)
        {
            throw new NotImplementedException();
        }
    }
}
