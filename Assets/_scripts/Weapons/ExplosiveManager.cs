using System.Collections.Generic;
using UnityEngine;

namespace _scripts.Weapons
{
    public class ExplosiveManager : MonoBehaviour, ISerializationCallbackReceiver
    {
        // public static ExplosiveManager instance;
        [SerializeField] private Queue<GameObject> _explosives = new Queue<GameObject>();
        [SerializeField] private List<GameObject> _serializedExplosivesData = new List<GameObject>();

        public List<GameObject> SerializedExplosivesData { get => _serializedExplosivesData; set => _serializedExplosivesData = value; }
        public Queue<GameObject> Explosives { get => _explosives; set => _explosives = value; }


        // void Awake()
        // {
        //     if (instance == null)
        //     {
        //         instance = this;
        //         DontDestroyOnLoad(gameObject);
        //     }
        //     else
        //     {
        //         Destroy(gameObject);
        //     }
        // }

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
            if (_explosives.Count != 0)
            {
                return _explosives.Dequeue();
            }
            Debug.Log("No explosives");
            return null;
        }
        
        // Called before Unity serializes the object
        public void OnBeforeSerialize()
        {
            _serializedExplosivesData.Clear();
            foreach (GameObject item in _explosives)
            {
                _serializedExplosivesData.Add(item);
            }
        }

        // Called after Unity deserializes the object
        public void OnAfterDeserialize()
        {
            _explosives.Clear();
            foreach (GameObject item in _serializedExplosivesData)
            {
                _explosives.Enqueue(item);
            }
        }
    }
}
