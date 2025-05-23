using System;
using _scritps.Systems;
using UnityEngine;

namespace _scripts.Systems
{
    public class MovementSystem: Base<IMovementController>
    {
        private CharacterController _controller;
        private float _speed;
        private Vector3 _movementDirection;

        protected override void Awake()
        {
            base.Awake();
           _controller=SystemMediator.GetCharacterController();
        }

        private void OnEnable()
        {
            _speed = SystemMediator.CurrentSpeed;
            SystemMediator.OnSpeedChanged += SpeedChanged;
            SystemMediator.OnMove += Move;
        }

        private void Update()
        {
            _controller.Move(_movementDirection * (_speed * Time.deltaTime));
        }

        private void Move(Vector3 direction)
        {
            Quaternion rotation = Quaternion.Euler(0, 45f, 0);
           _movementDirection = rotation*direction;
        }

        private void  SpeedChanged(float speed)
        {
            _speed = speed;
        }
        
        private void OnDisable()
        {
            SystemMediator.OnSpeedChanged -= SpeedChanged;
            SystemMediator.OnMove -= Move;
        }
    }
}