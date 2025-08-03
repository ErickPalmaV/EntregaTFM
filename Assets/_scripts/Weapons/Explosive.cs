using System;
using UnityEngine;
using System.Collections;
using _scripts.Debuffs;
using _scripts.Systems;
using Unity.VisualScripting;

namespace _scripts.Weapons
{
    public class Explosive : MonoBehaviour
    {
        [SerializeField] SO_ExplosiveData soExplosiveData;
        [SerializeField] private Rigidbody _rb;

        void Start()
        {
            _rb = GetComponent<Rigidbody>();
        }
        
        public void Throw()
        {
            _rb.linearVelocity = transform.forward * soExplosiveData.throwForce;
            Debug.Log("Started explosion countdown...");
            StartCoroutine(TriggerExplosionDelay());
        }

        private IEnumerator TriggerExplosionDelay()
        {
            yield return new WaitForSeconds(soExplosiveData.explosionDelay);
            Explode();
        }

        private void Explode()
        {
            Debug.Log("Started explosion...");
            Collider[] colliders = Physics.OverlapSphere(transform.position, soExplosiveData.explosionRadius);
            foreach (Collider nearby in colliders)
            {
                IDamageable damageable = nearby.gameObject.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    Debug.Log("exploded: " + nearby.name);
                    if (soExplosiveData.explosiveType == ExplosiveType.Basic)
                    {
                        damageable.TakeDamage(soExplosiveData.damage);
                    }
                    else if (soExplosiveData.explosiveType == ExplosiveType.Incendiary ||
                             soExplosiveData.explosiveType == ExplosiveType.Poison)
                    {
                        DotDebuff debuff = nearby.gameObject.AddComponent<DotDebuff>();
                        debuff.Init(soExplosiveData.debuff);
                    }
                }
            }
            Destroy(gameObject);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, soExplosiveData.explosionRadius);
        }
    }
}