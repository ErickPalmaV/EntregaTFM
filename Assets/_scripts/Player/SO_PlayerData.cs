using System;
using UnityEngine;

namespace _scripts.Player
{
    [CreateAssetMenu(fileName = "SO_PlayerData", menuName = "Player/PlayerData", order = 1)]
    public class SO_PlayerData : ScriptableObject
    {
        [Header("Health")]
        public int maxHealth = 100;
        [NonSerialized]
        public int currentHealth = 100;

        [Header("Movement")]
        public float movementSpeed = 10f;

        [Header("Dash")]
        public float dashSpeed = 20f;
        public float dashDuration = 0.2f;
        public float dashCooldown = 3f;
        public float invincibilityDuration=1.5f;

        [Header("Rotation")]
        public float rotationSpeed = 10.0f;
        public Vector3 currentLookDirection;

        [Header("Position")]
        public Vector3 initPosition;

        [Header("Interaction")]
        public float interactionRadius=5f;
    }
}
