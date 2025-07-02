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

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            rb.linearVelocity = transform.forward * projectileData.speed;
        }

        void Update()
        {
            float distanceTraveled = Vector3.Distance(startPosition, transform.position);
            if (distanceTraveled >= projectileData.range)
            {
                Destroy(gameObject);
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            Debug.Log("Collided");
            if (projectileData.destroyOnHit)
            {
                Destroy(gameObject);
            }
        }
    }
}