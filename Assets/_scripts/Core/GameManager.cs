using System;
using Unity.Cinemachine;
using UnityEngine;

namespace _scripts.Core
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private CinemachineConfiner3D cinemachineConfiner3D;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                cinemachineConfiner3D.BoundingVolume = GetComponent<BoxCollider>();
            }
        }
    }
}
