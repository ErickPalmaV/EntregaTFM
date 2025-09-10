using System;
using System.Collections;
using _scripts.Systems;
using _scripts.Core;
using UnityEngine;
using _scripts.Weapons;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering;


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
        [SerializeField] LayerMask whatIsTarget, whatIsInteractable;
        [SerializeField] Transform interactionPoint;
        [SerializeField] AnimatorController animatorController;
        Vector2 _direction;
        

        private WeaponManager weaponManager;
        private ExplosiveManager explosiveManager;
        [SerializeField]
        private bool canShoot = true;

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

        public float InteractionRadius
        {
            get => playerData.interactionRadius;
            set => playerData.interactionRadius = value;
        }

        public SO_PlayerData PlayerData { get => playerData; set => playerData = value; }
        public float DashCooldownTimer { get => _dashCooldownTimer; set => _dashCooldownTimer = value; }
        public bool CanShoot { get => canShoot; set => canShoot = value; }
        public Weapon Weapon { get => weapon; set => weapon = value; }
        public WeaponManager WeaponManager { get => weaponManager; set => weaponManager = value; }
        public ExplosiveManager ExplosiveManager { get => explosiveManager; set => explosiveManager = value; }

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
            inputManager.OnInteract += Interact;
            _direction = Vector2.zero;
        }

        private void Interact()
        {
            Collider [] cols = Physics.OverlapSphere(interactionPoint.position, InteractionRadius,whatIsInteractable);
            foreach(Collider col in cols)
            {
                if(col.TryGetComponent(out IInteractable interactable))
                {
                    interactable.Interact();    
                }
            }
        }

        private void SwitchExplosive()
        {
            if (canShoot)
            {
                explosiveManager.CycleExplosives();
                gameManager.SetSecondaryWeapons(explosiveManager.Explosives.ToList());
            }
        }

        private void ThrowExplosive()
        {
            if (canShoot)
            {
                Vector3 screenPos = Input.mousePosition;
                Ray ray = Camera.main.ScreenPointToRay(screenPos);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 300f, whatIsTarget))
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
                        Debug.LogWarning("explosiveManager.SerializedExplosivesData.Count: " + explosiveManager.SerializedExplosivesData.Count);//
                        gameManager.SetSecondaryWeapons(explosiveManager.Explosives.ToList());
                        SoundManager.Instance.PlayThrow();
                    }
                }
            }
        }

        private void PreviousWeapon()
        {
            if (canShoot)
            {
                weapon = weaponManager.GetPreviousWeapon();
                gameManager.ChangeWeapon(weapon);
            }
        }

        public void NextWeapon()
        {
            if (canShoot)
            {
                weapon = weaponManager.GetNextWeapon();
                gameManager.ChangeWeapon(weapon);
            }
        }

        public void SetWeapon(GameObject weaponPrefab)
        { 
            weapon = weaponManager.SetWeaponSlot(weaponPrefab);
            weapon.Configure(gameObject.tag);
            gameManager.ChangeWeapon(weapon);
        }

        private void Attack()
        {
            if (canShoot && weapon!=null)
            {
                weapon.Shoot();
                gameManager.PlayerShoot(weapon.CurrentBullets);
            }
        }
        
        public void Dead()
        {
            gameManager.PlayerDead();
        }
        
        public void TakeDamage(int damage)
        {
            OnDamaged?.Invoke(damage);
            if (!IsInvincible)
            {
                gameManager.PlayerDamaged(damage, transform);
                SoundManager.Instance.PlayHitSound();
            }
        }

        public void TakeHeal(int heal)
        {
            OnHealed?.Invoke(heal);
            gameManager.PlayerHealed(heal, transform);
        }

        private void LateUpdate()
        {
            animatorController.Movement(_direction);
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
            inputManager.OnRotate -= Rotate;
            inputManager.OnDeviceChange -= DeviceChange;
            inputManager.OnAttack -= Attack;
            inputManager.OnNextWeapon -= NextWeapon;
            inputManager.OnPreviousWeapon -= PreviousWeapon;
            inputManager.OnThrowExplosive -= ThrowExplosive;
            inputManager.OnSwitchExplosive -= SwitchExplosive;
            inputManager.OnInteract -= Interact;
        }

        private void Move(Vector2 direction)
        {    _direction = direction;
            var movement = new Vector3(direction.x, 0, direction.y);
            OnMove?.Invoke(movement);
        }

        private void HandleDash()
        {
            if (_dashCooldownTimer <= 0)
            {
                HandleDashInput?.Invoke();
                _dashCooldownTimer = playerData.dashCooldown;
                animatorController.Dahs();
                SoundManager.Instance.PlayDashSound();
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
                gameManager.PlayerDash(_dashCooldownTimer);
            }
        }
        public CharacterController GetCharacterController()
        {
            return characterController;
        }


        //Provisional -- Review this!!!
        public void SetAllWeapons()
        {
            StartCoroutine(SetAllWeaponsEnu());
        }
        private IEnumerator SetAllWeaponsEnu()
        {
            yield return new WaitForSeconds(0.5f);
            SetWeapon(gameManager.Weapons[0]);
            yield return new WaitForSeconds(0.5f);
            SetWeapon(gameManager.Weapons[1]);
        }

        private void OnDrawGizmos()
        {
            //for testing
            //Gizmos.DrawSphere(interactionPoint.position, InteractionRadius);
        }

    }
}