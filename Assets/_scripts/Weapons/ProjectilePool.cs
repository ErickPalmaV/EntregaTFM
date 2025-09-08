using System.Collections.Generic;
using UnityEngine;

namespace _scripts.Weapons
{
    public class ProjectilePool : MonoBehaviour
    {
        private List<GameObject> pooledProjectiles = new List<GameObject>();
        [SerializeField] private int initialsize = 20;
        [SerializeField] private ProjectileData[] projectiles;
        private Dictionary<ProjectileData, Queue<Projectile>> _poolDictionary;
        void Awake()
        {
            
            _poolDictionary = new Dictionary<ProjectileData, Queue<Projectile>>();
            
            foreach ( ProjectileData projectile in projectiles)
            {
                Queue<Projectile> projectileQueue = new Queue<Projectile>();
                for (int i = 0; i < initialsize; i++)
                {
                    Projectile newProjectile = CreateNewProjectile(projectile);
                    projectileQueue.Enqueue(newProjectile);
                }
                _poolDictionary.Add(projectile, projectileQueue);
            }
            Debug.Log("ProjectilePool");
        }
        
        public Projectile GetProjectile(ProjectileData data , string tagOwner)
        {
            if (_poolDictionary[data].Count > 0)
            {
                var projectileToSpawn = _poolDictionary[data].Dequeue();
                projectileToSpawn.gameObject.SetActive(true);
                projectileToSpawn.TagOrigin = tagOwner;
                return projectileToSpawn;
            }
            return null;
        }
        public void ReturnProjectile(Projectile projectile)
        {
            projectile.gameObject.SetActive(false);
            if (_poolDictionary.ContainsKey(projectile.ProjectileData))
            {
                _poolDictionary[projectile.ProjectileData].Enqueue(projectile);
            }
            else
            {
                Debug.LogWarning($"Trying to return a projectile ({projectile.name}) to a non-existent pool. It will be destroyed instead.");
                Destroy(projectile.gameObject);
            }
        }

        private Projectile CreateNewProjectile(ProjectileData projectile)
        {
            GameObject newProjectile = Instantiate(projectile.projectilePrefab);
            Projectile newProjectileScript = newProjectile.GetComponent<Projectile>();
            newProjectileScript.Pool = this;
            newProjectile.SetActive(false);
            return newProjectileScript;
        }
    }
    
}
