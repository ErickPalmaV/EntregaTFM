using System;
using Unity.Cinemachine;
using UnityEngine;

namespace _scripts.Core
{
    public class CamaraSwitcher : MonoBehaviour
    {
        [SerializeField] private CinemachineConfiner3D cinemachineConfiner3D;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                Debug.Log("Hola");
                cinemachineConfiner3D.BoundingVolume = GetComponent<BoxCollider>();
                Debug.Log("si llego");
            }

        }
    }
}
