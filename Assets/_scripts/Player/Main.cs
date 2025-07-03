using System;
using _scripts.Systems;
using _scripts.Core;
using UnityEngine;
using _scripts.Weapons;


namespace _scripts.Player
{
    public class Main : MonoBehaviour , IMovementController, IRotationController
    {
        [SerializeField] InputManager inputManager;
        [SerializeField] CharacterController characterController;
        [SerializeField] Weapon weapon;
        [SerializeField] private float movementSpeed = 10f;
        [SerializeField] Transform body;
        private float _previousSpeed;
        public event Action<float> OnSpeedChanged;
        public event Action<Vector3> OnMove;
        public event Action<Vector2> OnRotate;
        public event Action<Device> OnDeviceChanged;
        public Transform BodyTransform => body;
        public float CurrentSpeed
        {
            get => movementSpeed;
            private set
            {
                movementSpeed = value;
                _previousSpeed = movementSpeed;
                OnSpeedChanged?.Invoke(movementSpeed);
            }
        }
        
        private void Awake()
        {
            _previousSpeed = movementSpeed;
        }

        private void OnEnable()
        {
            inputManager.OnMove += Move;
            inputManager.OnRotate += Rotate;
            inputManager.OnDeviceChange += DeviceChange;
            inputManager.OnAttack += Attack;
        }

        private void Attack()
        {
            weapon.Shoot();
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
        
        
        private void OnValidate() // Funcion que es llamada unicamente dentro del editor, es lanzado cuando el script es cargado o cuando hay algun cambio de valores en el inspector
        {
            if (Application.isPlaying && Mathf.Abs(movementSpeed - _previousSpeed)> float.Epsilon)
            {
                CurrentSpeed = movementSpeed;
            }
            else
            {
                _previousSpeed = movementSpeed;
            }
        }

        
    }
}

