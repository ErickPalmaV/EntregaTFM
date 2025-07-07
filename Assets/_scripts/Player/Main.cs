using System;
using System.Collections;
using _scripts.Systems;
using _scripts.Core;
using UnityEngine;


namespace _scripts.Player
{
    public class Main : MonoBehaviour , IMovementController, IRotationController, IDamageable
    {
       
        [SerializeField] InputManager inputManager;
        [SerializeField] CharacterController characterController;
<<<<<<< Updated upstream
        [SerializeField] private float movementSpeed = 10f;
        [SerializeField] private float dashSpeed = 10f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private bool isDashing = false;
        [SerializeField] Transform body;
    
       
=======
        [SerializeField] Weapon weapon;
        [SerializeField] SO_PlayerData playerData;
        [SerializeField] Transform body;
        [SerializeField] RotationLook rotationLook;
>>>>>>> Stashed changes
        public event Action<Vector3> OnMove;
        public Transform BodyTransform { get => body; }
        public event Action<Vector2> OnRotate;
        public event Action<Device> OnDeviceChanged;
<<<<<<< Updated upstream
        public event Action OnDash;
        public Transform BodyTransform => body;
        public float CurrentSpeed
        {
            get => movementSpeed;
        }

        public float DashSpeed { get => dashSpeed; set => dashSpeed = value; }
        public float DashDuration { get => dashDuration; set => dashDuration = value; }


=======
        public event Action HandleDashInput;
        public event Action<int> OnDamaged;
        public event Action<int> OnHealed;
        public event Action OnRevived;

        public float InvincibilityDuration => playerData.invincibilityDuration;
        public bool IsInvincible { get; set; }
        
        private float _dashCooldownTimer;
        public float CurrentSpeed => playerData.movementSpeed;
        public float rotationSpeed => playerData.rotationSpeed;
        public bool IsDashing { get ; set ; }
        public float DashSpeed => playerData.dashSpeed;
        public float DashDuration => playerData.dashDuration;
        public int MaxHealth => playerData.maxHealth;
        public int CurrentHealth
        {
            get => playerData.currentHealth;
            set => playerData.currentHealth = value;
        }

        
        public Vector3 CurrentLookDirection
        {
            get => playerData.currentLookDirection;
            set => playerData.currentLookDirection = value;
        }
        
>>>>>>> Stashed changes
        private void OnEnable()
        {
            inputManager.OnMove += Move;
            inputManager.OnRotate += Rotate;
<<<<<<< Updated upstream
            inputManager.OnDeviceChange +=DeviceChange;
            inputManager.OnDash += Dash;
=======
            inputManager.OnDeviceChange += DeviceChange;
            inputManager.OnAttack += Attack;
            inputManager.OnDash += HandleDash;
        }

       

        public void Dead()
        {
            Destroy(gameObject);
>>>>>>> Stashed changes
        }

        private void Dash()
        {
            OnDash?.Invoke();
        }
        
<<<<<<< Updated upstream
=======
        public void TakeDamage(int damage)
        {
            OnDamaged?.Invoke(damage);
        }

>>>>>>> Stashed changes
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
            inputManager.OnDash -= HandleDashInput;
        }

        private void Move(Vector2 direction)
        {
            var movement = new Vector3(direction.x, 0, direction.y);
            OnMove?.Invoke(movement);
        }

        private void HandleDash()
        {
            if (_dashCooldownTimer <= 0)
            {
                HandleDashInput?.Invoke();
                _dashCooldownTimer = playerData.dashCooldown;
            }
            else
            {
                Debug.Log($"Dash on cooldown. Remaining: {_dashCooldownTimer:F2}s");
            }
        }
        private void Update()
        {
            if (_dashCooldownTimer > 0)
            {
                _dashCooldownTimer -= Time.deltaTime;
            }
        }
        public CharacterController GetCharacterController()
        {
            return characterController;
        }
<<<<<<< Updated upstream
=======
        
>>>>>>> Stashed changes
    }
}

