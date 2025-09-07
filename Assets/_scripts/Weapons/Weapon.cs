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
        [SerializeField] private ProjectileData projectileData;
        [SerializeField] private ProjectilePool projectilePool;
        private float nextFireTime = 0f;
        private bool canShoot = false;
        private int currentBullets;
        private string ownerTag;

        public int CurrentBullets { get => currentBullets; set => currentBullets = value; }
        public WeaponData WeaponData { get => weaponData; set => weaponData = value; }

        public void Configure( string entityTagOrigin)
        {
            ownerTag = entityTagOrigin;
        }

        void Start()
        {
            currentBullets = weaponData.AmmoCapacity;
            gameObject.transform.localPosition = weaponData.startLocalPosition;
            try
            {
                projectilePool = GameObject.FindWithTag("ProjectilePool").GetComponent<ProjectilePool>();
            }
            catch (System.Exception ex)
            {
                Debug.Log("Couldn't get projectile pool.");
                Debug.Log(ex.Message);
            }
            
        }

        void Update()
        {
            if (Time.time >= nextFireTime)
            {
                canShoot = true;
                nextFireTime = Time.time + 1f / weaponData.FireRate;
            }
        }

        public void Shoot()
        {
            if (currentBullets > 0 || currentBullets == -1)
            {
                if (canShoot)
                {
                    switch (weaponData.firingMode)
                    {
                        case FiringMode.SemiAutomatic:
                            canShoot = false;
                            switch (weaponData.weaponType)
                            {
                                case WeaponType.ShortGun:
                                    SoundManager.Instance.PlayRevolverShotSound();
                                    SimpleFire();
                                    break;
                                case WeaponType.Rifle:
                                    SoundManager.Instance.PlayRifleShotSound();
                                    if (weaponData.IsBurstFire)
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
            currentBullets = weaponData.AmmoCapacity;
        }

        private void SimpleFire()
        {
            if (weaponData.muzzleFlashPrefab != null)
            {
                Instantiate(weaponData.muzzleFlashPrefab,  firePoint);
            }
            float spreadPercent = Random.Range(weaponData.SpreadPercentageMin/100, weaponData.SpreadPercentageMax/100);
            float deviation = weaponData.MaxSpreadAngle * spreadPercent;
            float x = Random.Range(-deviation, deviation);
            Quaternion spreadRotation = Quaternion.Euler(x, 0, 0);
            Vector3 shootDirection = spreadRotation * firePoint.forward;
            Projectile projectile = projectilePool.GetProjectile(projectileData , ownerTag);
            if (projectile)
            {
                var obj = projectile.gameObject;
                obj.transform.position = firePoint.position;
                obj.transform.rotation = Quaternion.LookRotation(shootDirection);
                obj.SetActive(true);
                projectile.Launch();
            }
        }
        
        IEnumerator BurstFire()
        {
            for (int i = 0; i < weaponData.BurstProjectileCount; i++)
            {
                SimpleFire();
                yield return new WaitForSeconds(.05f);
            }
        }

        public void SetPool(ProjectilePool pool)
        {
            if (pool != null)
            {
                projectilePool = pool;
            }
        }
    }
}