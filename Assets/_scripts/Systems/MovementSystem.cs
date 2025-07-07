using System;
using System.Collections;
using _scritps.Systems;
<<<<<<< Updated upstream
using UnityEditor.ShaderGraph.Internal;
=======
using System.Collections;
>>>>>>> Stashed changes
using UnityEngine;

namespace _scripts.Systems
{
    public class MovementSystem: Base<IMovementController>
    {
        private CharacterController _controller;
        private Vector3 _movementDirection;
<<<<<<< Updated upstream
        private bool _isDashing;
=======
        private Vector3 _dashDirection;
        private bool isDashing;
>>>>>>> Stashed changes

        protected override void Awake()
        {
            base.Awake();
           _controller=SystemMediator.GetCharacterController();
        }

        private void OnEnable()
        {
            SystemMediator.OnMove += Move;
<<<<<<< Updated upstream
            SystemMediator.OnDash += DashHandler;
=======
            SystemMediator.HandleDashInput += HandleDash;
>>>>>>> Stashed changes
        }

        private void DashHandler()
        {
            StartCoroutine(Dash());
        }
        
        private IEnumerator Dash()
        {
            _isDashing = true;
            float startTime = Time.time;
            Vector3 dashDirection = _movementDirection;
            if (dashDirection == Vector3.zero)
            {
                dashDirection = transform.forward;
            }
            while (Time.time < startTime + SystemMediator.DashDuration)
            {
                _controller.Move(dashDirection * (SystemMediator.DashSpeed * Time.deltaTime));
                yield return null; 
            }
            _isDashing = false;
        }
        
        private void Update()
        {
<<<<<<< Updated upstream
            _controller.Move(_movementDirection * ( SystemMediator.CurrentSpeed * Time.deltaTime));
=======
            if (!SystemMediator.IsDashing)
            {
                _controller.Move(_movementDirection * ( SystemMediator.CurrentSpeed * Time.deltaTime));
            }
>>>>>>> Stashed changes
        }

        private void Move(Vector3 direction)
        {
            Quaternion rotation = Quaternion.Euler(0, 45f, 0);
           _movementDirection = rotation*direction;
        }
<<<<<<< Updated upstream
=======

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
        
>>>>>>> Stashed changes
        private void OnDisable()
        {
            SystemMediator.OnMove -= Move;
            SystemMediator.HandleDashInput -= HandleDash;
        }
        
    }
}