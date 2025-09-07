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

        private string tagOrigin;
        public string TagOrigin { set => tagOrigin = value;}
        public SO_ExplosiveData SoExplosiveData { get => soExplosiveData; set => soExplosiveData = value; }

        void Start()
        {
            _rb = GetComponent<Rigidbody>();
        }
        
        public void Throw(Vector3 endPosition)
        {
            // _rb.linearVelocity = transform.forward * soExplosiveData.throwForce;
            StartCoroutine(ThrowCoroutine(endPosition));
            Debug.Log("Started explosion countdown...");
            StartCoroutine(TriggerExplosionDelay());
        }
        
        private IEnumerator ThrowCoroutine(Vector3 endPosition)
        {
            Vector3 startPosition = transform.position;
            Debug.Log(startPosition);
            Debug.Log(endPosition);
            while (transform.position != endPosition )
            {
                // Aplicar el movimiento del dash
                transform.position = Vector3.MoveTowards(transform.position, endPosition, Time.deltaTime * 20);
                yield return null; // Esperar al siguiente frame
            }
        }

        private IEnumerator TriggerExplosionDelay()
        {
            yield return new WaitForSeconds(soExplosiveData.explosionDelay);
            Explode();
        }

        private void Explode()
        {
            Debug.Log("Started explosion...");
            if (soExplosiveData.explosionFXPrefab != null)
            {
                Instantiate(soExplosiveData.explosionFXPrefab, new Vector3(transform.position.x, 1, transform.position.z), this.transform.rotation);
            }
            SoundManager.Instance.PlayExplosionSound();
            Collider[] colliders = Physics.OverlapSphere(transform.position, soExplosiveData.explosionRadius);
            foreach (Collider nearby in colliders)
            {
                IDamageable damageable = nearby.gameObject.GetComponent<IDamageable>();
                if (damageable != null && !nearby.gameObject.CompareTag(tagOrigin))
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