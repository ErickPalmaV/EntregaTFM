using System;
using System.Collections;
using _scritps.Systems;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

namespace _scripts.Systems
{
    public class MovementSystem: Base<IMovementController>
    {
        private CharacterController _controller;
        private Vector3 _movementDirection;
        private bool _isDashing;

        protected override void Awake()
        {
            base.Awake();
           _controller=SystemMediator.GetCharacterController();
        }

        private void OnEnable()
        {
            SystemMediator.OnMove += Move;
            SystemMediator.OnDash += DashHandler;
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
            _controller.Move(_movementDirection * ( SystemMediator.CurrentSpeed * Time.deltaTime));
        }

        private void Move(Vector3 direction)
        {
            Quaternion rotation = Quaternion.Euler(0, 45f, 0);
           _movementDirection = rotation*direction;
        }
        private void OnDisable()
        {
            SystemMediator.OnMove -= Move;
        }
        
    }
}