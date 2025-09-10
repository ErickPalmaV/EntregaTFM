using System;
using _scripts.Systems;
using _scripts.Core;
using UnityEngine;

namespace _scripts.Weapons
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] ProjectileData projectileData;
        private Rigidbody rb;
        private Vector3 startPosition;
        private string tagOrigin;
        private ProjectilePool pool;
        public ProjectilePool Pool { set => pool = value; }
        public string TagOrigin { set => tagOrigin = value;}
        public ProjectileData ProjectileData { get => projectileData;}

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }
        
        void Update()
        {
            float distanceTraveled = Vector3.Distance(startPosition, transform.position);
            if (distanceTraveled >= projectileData.range)
            {
                pool.ReturnProjectile(this);
            }
        }


        public void Launch()
        {
            startPosition = transform.position;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            // Aplica la velocidad en la dirección a la que ya está apuntando
            rb.linearVelocity = transform.forward * projectileData.speed;
        }

        void OnCollisionEnter(Collision other)
        {
            //Debug.Log(other.gameObject.name);
            SoundManager.Instance.PlayBulletImpactSound();
            IDamageable damageable = other.gameObject.GetComponent<IDamageable>();
            if (damageable != null)
            {
                try
                {
                    if (tagOrigin != null && !other.gameObject.CompareTag(tagOrigin))
                    {
                        damageable.TakeDamage(projectileData.damage);
                    }
                }
                catch (Exception e)
                {
                    Debug.Log(e);
                }
            }
            Instantiate(projectileData.impactEffectPrefab, transform.position, Quaternion.identity);
            pool.ReturnProjectile(this);
        }
    }
}