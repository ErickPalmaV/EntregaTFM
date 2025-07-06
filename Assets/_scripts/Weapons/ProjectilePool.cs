using System.Collections.Generic;
using UnityEngine;

namespace _scripts.Weapons
{
    public class ProjectilePool : MonoBehaviour
    {

        private List<GameObject> pooledProjectiles = new List<GameObject>();
        private int amountToPool = 20;

        [SerializeField] private GameObject projectilePrefab;

        void Start()
        {
            for (int i = 0; i < amountToPool; i++)
            {
                GameObject obj = Instantiate(projectilePrefab);
                obj.SetActive(false);
                pooledProjectiles.Add(obj);
            }
        }

        public GameObject GetPooledObject()
        {
            
            for (int i = 0; i < pooledProjectiles.Count; i++)
            {
                if (!pooledProjectiles[i].activeInHierarchy)
                {
                    return pooledProjectiles[i];
                }
            }

            return null;
        }
    }
}
