using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _scripts.Weapons
{
    public class ExplosiveManager : MonoBehaviour, ISerializationCallbackReceiver
    {
        [SerializeField] private LimitedQueue<GameObject> _explosives;
        [SerializeField] private List<GameObject> _serializedExplosivesData = new List<GameObject>();
        [SerializeField] private int capacity;

        public List<GameObject> SerializedExplosivesData { get => _serializedExplosivesData; set => _serializedExplosivesData = value; }
        public LimitedQueue<GameObject> Explosives { get => _explosives; set => _explosives = value; }

        private void Start()
        {
            _explosives =  new LimitedQueue<GameObject>(capacity);
        }

        public void AddExplosive(GameObject explosive)
        {
            try
            {
                _explosives.Enqueue(explosive);
            }
            catch (Exception ex)
            {
                Debug.Log(ex);
            }
            OnBeforeSerialize();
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
            if (_explosives != null)
            {
                foreach (GameObject item in _explosives)
                {
                    _serializedExplosivesData.Add(item);
                }
            }
            
        }

        // Called after Unity deserializes the object
        public void OnAfterDeserialize()
        {
            if (_explosives != null)
            {
                _explosives.Clear();
                foreach (GameObject item in _serializedExplosivesData)
                {
                    try
                    {
                        _explosives.Enqueue(item);
                    }
                    catch (Exception ex)
                    {
                        Debug.Log(ex);
                    }
                }
            }
        }
    }
}
