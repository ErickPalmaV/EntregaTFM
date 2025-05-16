using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _scripts.Core
{
    [CreateAssetMenu(fileName = "InputManager", menuName = "Systems/InputManager", order = 1)]
    public  class InputManager : ScriptableObject
    {
        private InputSystem_Actions _controls;
        public event Action<Vector2> OnMove;
        public event Action OnJump;
        public event Action OnDash;
        public event Action<Vector2, bool> OnRotate;

        private void OnEnable()
        {
            _controls = new InputSystem_Actions();
            _controls.Player.Enable();
            _controls.Player.Move.performed += Move;
            _controls.Player.Move.canceled += Move;
            _controls.Player.LookAtCursor.performed += Rotate;
            _controls.Player.LookAtCursor.canceled += Rotate;
            _controls.Player.LookStickDirection.performed += Rotate;
            _controls.Player.LookStickDirection.canceled += Rotate;
        }
        private void OnDisable()
        {
            _controls.Player.Move.performed -= Move;
            _controls.Player.Move.canceled -= Move;
            _controls.Player.LookAtCursor.performed -= Rotate;
            _controls.Player.LookAtCursor.canceled -= Rotate;
            _controls.Player.LookStickDirection.performed -= Rotate;
            _controls.Player.LookStickDirection.canceled -= Rotate;
            _controls.Player.Disable();
            
        }
        private void Rotate(InputAction.CallbackContext context)
        {
            OnRotate?.Invoke(context.ReadValue<Vector2>(),
                context.control.device.name?.Contains("Mouse") ?? false);
        }
        private void Move(InputAction.CallbackContext context)
        { 
            OnMove?.Invoke(context.ReadValue<Vector2>());
        }
        private void Jump(InputAction.CallbackContext context)
        {
            OnJump?.Invoke();
        }

        private void Dash(InputAction.CallbackContext context)
        {
            OnDash?.Invoke();
        }
        
        private void UpdateLastUsedDevice(InputAction.CallbackContext context)
        {
            InputDevice device = context.control.device;
        }
    }

}
