using _scripts.Systems;
using _scripts.Core;
using UnityEngine;
using System.Collections;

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
            }

        }

        private void SimpleFire()
        {
            float spreadPercent = Random.Range(weaponData.spreadPercentageMin/100, weaponData.spreadPercentageMax/100);
            float deviation = weaponData.maxSpreadAngle * spreadPercent;

            float y = Random.Range(-deviation, deviation);
            float x = Random.Range(-deviation, deviation);
            Quaternion spreadRotation = Quaternion.Euler(x, y, 0);

            Vector3 shootDirection = spreadRotation * firePoint.forward;

            Instantiate(weaponData.defaultProjectileData.projectilePrefab, firePoint.position, Quaternion.LookRotation(shootDirection));
        }
        
        IEnumerator BurstFire()
        {
            for (int i = 0; i < weaponData.fireRate; i++)
            {
                SimpleFire();
                yield return new WaitForSeconds(.05f);
            }
        }
    }
}