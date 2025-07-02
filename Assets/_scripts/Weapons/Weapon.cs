using System;
using _scripts.Systems;
using _scripts.Core;
using UnityEngine;

namespace _scripts.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] InputManager inputManager;
        [SerializeField] WeaponData weaponData;
        [SerializeField] private Transform firePoint;
        private float nextFireTime = 0f;
        private bool canShoot = false;

        private void OnEnable()
        {
            inputManager.OnAttack += Shoot;
        }
        
        void Update()
        {
            if (Time.time >= nextFireTime)
            {
                canShoot = true;
                nextFireTime = Time.time + 1f / weaponData.fireRate;
            }
        }

        private void Shoot()
        {
            if (canShoot)
            {
                Debug.Log(string.Format("Shoot with {0}", weaponData.weaponName));
                switch (weaponData.firingMode)
                {
                    case FiringMode.SemiAutomatic:
                        canShoot = false;
                        GameObject projectile = Instantiate(weaponData.defaultProjectileData.projectilePrefab, firePoint.position, firePoint.rotation);
                        break;
                    case FiringMode.Automatic:
                        // code block
                        break;
                    default:
                        // code block
                        break;
                }
            }
            
        }
    }
}