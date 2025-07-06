using _scripts.Systems;
using _scripts.Core;
using UnityEngine;
using System.Collections;

namespace _scripts.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] WeaponData weaponData;
        [SerializeField] private Transform firePoint;
        [SerializeField] private ProjectilePool projectilePool;
        private float nextFireTime = 0f;
        private bool canShoot = false;
        private int currentBullets;

        void Start()
        {
            currentBullets = weaponData.ammoCapacity;
        }

        void Update()
        {
            if (Time.time >= nextFireTime)
            {
                canShoot = true;
                nextFireTime = Time.time + 1f / weaponData.fireRate;
            }
        }

        public void Shoot()
        {
            if (currentBullets > 0 || currentBullets == -1)
            {
                if (canShoot)
                {
                    Debug.Log(string.Format("Shoot with {0}", weaponData.weaponName));
                    switch (weaponData.firingMode)
                    {
                        case FiringMode.SemiAutomatic:
                            canShoot = false;
                            switch (weaponData.weaponType)
                            {
                                case WeaponType.ShortGun:
                                    SimpleFire();
                                    break;
                                case WeaponType.Rifle:
                                    if (weaponData.isBurstFire)
                                    {
                                        StartCoroutine(BurstFire());
                                    }
                                    else
                                    {
                                        SimpleFire();
                                    }
                                    break;
                                case WeaponType.Shotgun:
                                    //TODO: ADD LOGIC FOR SHOTGUNS
                                    break;
                                default:
                                    break;
                            }
                            break;
                        case FiringMode.Automatic:
                            //TODO: ADD LOGIC FOR AUTOMATIC FIRE
                            break;
                        default:
                            break;
                    }
                    if (currentBullets != -1)
                    {
                        currentBullets -= weaponData.ammoConsumedPerShot;
                    }
                }
            }
            else
            {
                StartCoroutine(Recargar());
            }
        }

        IEnumerator Recargar()
        {
            Debug.Log("Reloading...");
            yield return new WaitForSeconds(weaponData.reloadTime);
            currentBullets = weaponData.ammoCapacity;
        }

        private void SimpleFire()
        {
            float spreadPercent = Random.Range(weaponData.spreadPercentageMin/100, weaponData.spreadPercentageMax/100);
            float deviation = weaponData.maxSpreadAngle * spreadPercent;

            float y = Random.Range(-deviation, deviation);
            float x = Random.Range(-deviation, deviation);
            Quaternion spreadRotation = Quaternion.Euler(x, y, 0);

            Vector3 shootDirection = spreadRotation * firePoint.forward;

            GameObject projectile = projectilePool.GetPooledObject();

            if (projectile != null)
            {
                projectile.transform.position = firePoint.position;
                projectile.transform.rotation = Quaternion.LookRotation(shootDirection);
                projectile.SetActive(true);
            }
        }
        
        IEnumerator BurstFire()
        {
            for (int i = 0; i < weaponData.burstProjectileCount; i++)
            {
                SimpleFire();
                yield return new WaitForSeconds(.05f);
            }
        }
    }
}