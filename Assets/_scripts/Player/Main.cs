using System;
using _scripts.Systems;
using _scripts.Core;
using UnityEngine;


namespace _scripts.Player
{
    public class Main : MonoBehaviour , IMovementController, IRotationController
    {
       
        [SerializeField] InputManager inputManager;
        [SerializeField] CharacterController characterController;
        [SerializeField] private float movementSpeed = 10f;
        [SerializeField] private float dashSpeed = 10f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private bool isDashing = false;
        [SerializeField] Transform body;
    
       
        public event Action<Vector3> OnMove;
        public event Action<Vector2> OnRotate;
        public event Action<Device> OnDeviceChanged;
        public event Action OnDash;
        public Transform BodyTransform => body;
        public float CurrentSpeed
        {
            get => movementSpeed;
        }

        public float DashSpeed { get => dashSpeed; set => dashSpeed = value; }
        public float DashDuration { get => dashDuration; set => dashDuration = value; }


        private void OnEnable()
        {
            inputManager.OnMove += Move;
            inputManager.OnRotate += Rotate;
            inputManager.OnDeviceChange +=DeviceChange;
            inputManager.OnDash += Dash;
        }

        private void Dash()
        {
            OnDash?.Invoke();
        }
        
        private void DeviceChange(Device device)
        {
            OnDeviceChanged?.Invoke(device);
        }

        private void Rotate(Vector2 direction)
        {
            OnRotate?.Invoke(direction);
        }

        private void OnDisable()
        {
            inputManager.OnMove -= Move;
        }

        private void Move(Vector2 direction)
        {
            var movement = new Vector3(direction.x, 0, direction.y);
            OnMove?.Invoke(movement);
        }

        public CharacterController GetCharacterController()
        {
            return characterController;
        }
    }
}

