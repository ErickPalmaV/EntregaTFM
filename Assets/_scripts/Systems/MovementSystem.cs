using System.Collections;
using _scritps.Systems;
using UnityEngine;

namespace _scripts.Systems
{
    public class MovementSystem: Base<IMovementController>
    {
        private CharacterController _controller;
        private Vector3 _movementDirection;
        private Vector3 _dashDirection;
        private bool isDashing;
        public float timeBetweenSteps = 0.1f; 
        private float stepTimer;
        protected override void Awake()
        {
            base.Awake();
           _controller=SystemMediator.GetCharacterController();
        }

        private void OnEnable()
        {
            SystemMediator.OnMove += Move;
            SystemMediator.HandleDashInput += HandleDash;
        }
        
        private void Update()
        {
            if (_movementDirection.magnitude > 0.1f)
            {
                stepTimer += Time.deltaTime;
                if (stepTimer >= timeBetweenSteps)
                {
                    SoundManager.Instance.PlayStepsSound();
                    stepTimer = 0f;
                }
            }
            else
            {
                stepTimer = 0f;
            }
            if (!SystemMediator.IsDashing)
            {
                _controller.Move(_movementDirection * ( SystemMediator.CurrentSpeed * Time.deltaTime));
            }
        }

        private void Move(Vector3 direction)
        {
            Quaternion rotation = Quaternion.Euler(0, 45f, 0);
           _movementDirection = rotation*direction;
        }
        
        private void HandleDash()
        {
            StartCoroutine(DashCoroutine());
        }

        private IEnumerator DashCoroutine()
        {
            SystemMediator.IsDashing = true;
            SystemMediator.IsInvincible = true;
            float startTime = Time.time;
            bool Dashfoward = false;
            // Si el personaje está quieto, que el dash sea hacia adelante
            if (_movementDirection == Vector3.zero)
            {
                _movementDirection = SystemMediator.CurrentLookDirection;
                Dashfoward = true;
            }
            while (Time.time < startTime + SystemMediator.DashDuration)
            {
                // Aplicar el movimiento del dash
                _controller.Move(_movementDirection * (SystemMediator.DashSpeed * Time.deltaTime));
                yield return null; // Esperar al siguiente frame
            }
            if (Dashfoward)
            {
                Move(Vector3.zero);
            }
            SystemMediator.IsDashing = false;
            yield return new WaitForSeconds(SystemMediator.DashDuration - SystemMediator.InvincibilityDuration);
            SystemMediator.IsInvincible = false;
        }

        private void OnDisable()
        {
            SystemMediator.OnMove -= Move;
            SystemMediator.HandleDashInput -= HandleDash;
        }
        
    }
}