using System;
using UnityEngine;

namespace _scritps.Systems
{
    public abstract class Base<T> : MonoBehaviour
    {
        protected T SystemMediator;
        protected virtual void Awake()
        {
            Transform root = transform.root;
            if (root != null)
            {
                SystemMediator = transform.root.GetComponent<T>();
                if (SystemMediator == null)
                {
                    Debug.LogError($"{typeof(T)} is null, in '{root.name}' to '{gameObject.name}'.", this);
                }
            }
            else
            {
                Debug.LogError($"'{root.name}' is null, in '{gameObject.name}'.", this);
            }
        }
    }
}
