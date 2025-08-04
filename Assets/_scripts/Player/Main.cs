using System;
using System.Collections;
using _scripts.Systems;
using _scripts.Core;
using UnityEngine;
using _scripts.Weapons;


namespace _scripts.Player
{
    public class Main : MonoBehaviour , IMovementController, IRotationController, IDamageable
    {
        [SerializeField] InputManager inputManager;
        [SerializeField] CharacterController characterController;
        [SerializeField] Weapon weapon;
        [SerializeField] SO_PlayerData playerData;
        [SerializeField] Transform body;
        [SerializeField] SO_GameManager gameManager;
        [SerializeField] LayerMask layerMask;

        private WeaponManager weaponManager;
        private ExplosiveManager explosiveManager;

        public event Action<Vector3> OnMove;
        public Transform BodyTransform { get => body; }
        public event Action<Vector2> OnRotate;
        public event Action<Device> OnDeviceChanged;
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

        public Vector3 InitPosition
        {
            get => playerData.initPosition;
            set => playerData.initPosition = value;
        }
        public SO_PlayerData PlayerData { get => playerData; set => playerData = value; }

        private void Awake()
        {
            gameManager.player = this;
            InitPosition = transform.position;
            weaponManager=GetComponent<WeaponManager>();
            explosiveManager=GetComponent<ExplosiveManager>();
        }

        private void OnEnable()
        {
            inputManager.OnMove += Move;
            inputManager.OnRotate += Rotate;
            inputManager.OnDeviceChange += DeviceChange;
            inputManager.OnAttack += Attack;
            inputManager.OnDash += HandleDash;
            inputManager.OnNextWeapon += NextWeapon;
            inputManager.OnPreviousWeapon += PreviousWeapon;
            inputManager.OnThrowExplosive += ThrowExplosive;
            inputManager.OnSwitchExplosive += SwitchExplosive;
            weapon.Configure(gameObject.tag);
        }

        private void SwitchExplosive()
        {
            explosiveManager.CycleExplosives();
        }

        private void ThrowExplosive()
        {
            Vector3 screenPos = Input.mousePosition;
            Ray ray = Camera.main.ScreenPointToRay(screenPos);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 300f,layerMask))
            {
                // La coordenada exacta de la colisión en el mundo.
                Vector3 worldPositionRaycast = hit.point;
                Debug.Log($"Posición en el mundo sobre el objeto '{hit.collider.name}': {worldPositionRaycast}");
                GameObject explosivePrefab = explosiveManager.GetExplosive();
                if (explosivePrefab != null)
                {
                    GameObject explosive = Instantiate(explosivePrefab, body.position, body.rotation);
                    Explosive explosiveScript = explosive.GetComponent<Explosive>();
                    explosiveScript.TagOrigin = gameObject.tag;
                    explosiveScript.Throw(worldPositionRaycast);
                }
            }
        }

        private void PreviousWeapon()
        {
            weapon = weaponManager.GetPreviousWeapon();
            gameManager.ChangeWeapon(weapon);
        }

        private void NextWeapon()
        {
            weapon = weaponManager.GetNextWeapon();
            gameManager.ChangeWeapon(weapon);
        }

        private void Attack()
        {
            weapon.Shoot();
            gameManager.PlayerShoot(weapon.CurrentBullets);
        }
        
        public void Dead()
        {
            gameManager.PlayerDead();
        }
        
        public void TakeDamage(int damage)
        {
            OnDamaged?.Invoke(damage);
            gameManager.PlayerDamaged(damage, transform);
        }

        public void TakeHeal(int heal)
        {
            OnHealed?.Invoke(heal);
            gameManager.PlayerHealed(heal, transform);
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

       
    }
}