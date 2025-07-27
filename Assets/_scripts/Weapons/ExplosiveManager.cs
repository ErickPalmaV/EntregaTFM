using System.Collections.Generic;
using UnityEngine;

namespace _scripts.Weapons
{
    public class ExplosiveManager : MonoBehaviour
    {
        public static ExplosiveManager instance;
        [SerializeField] private Queue<GameObject> _explosives = new Queue<GameObject>();
        [SerializeField] private Transform throwPoint;


        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void CycleExplosives()
        {
            if (_explosives.Count == 0)
            {
                Debug.Log("No explosives");
            }

            GameObject front = _explosives.Dequeue();
            _explosives.Enqueue(front);
        }

        // Update is called once per frame
        public GameObject GetExplosive()
        {
            return _explosives.Dequeue();
        }
    }
}
