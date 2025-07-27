using UnityEngine;
using System.Collections;
using _scripts.Systems;

namespace _scripts.Weapons
{
    public class Explosive : MonoBehaviour
    {
        [SerializeField] SO_ExplosiveData soExplosiveData;
        private Rigidbody _rb;
        private string tagOrigin;

        void Start()
        {
            _rb = GetComponent<Rigidbody>();
        }
        
        public void Throw()
        {
            _rb.linearVelocity = transform.forward * soExplosiveData.throwForce;
            Debug.Log("Started explosion countdown...");
            StartCoroutine(TriggerExplosionDelay());
            Explode();
        }

        private IEnumerator TriggerExplosionDelay()
        {
            yield return new WaitForSeconds(soExplosiveData.explosionDelay);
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
                    if (!nearby.gameObject.CompareTag(tagOrigin))
                    {
                        damageable.TakeDamage(soExplosiveData.damage); 
                    
                    }
                }
            }
        }
        
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, soExplosiveData.explosionRadius);
        }
    }
}