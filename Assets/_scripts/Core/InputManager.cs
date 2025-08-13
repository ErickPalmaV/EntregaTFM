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
        public event Action OnDash;
        public event Action<Vector2> OnRotate;
        public event Action<Device> OnDeviceChange;
        public event Action OnShowUI;
        public event Action OnShowInventory;
        public event Action OnAttack;
        public event Action OnNextWeapon;
        public event Action OnPreviousWeapon;
        public event Action OnCancel;
        public event Action OnContinue;
        public event Action OnThrowExplosive;
        public event Action OnSwitchExplosive;
        public event Action OnInteract;
        
        
        private InputDevice _currentDevice;
        private Device _device;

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
            _controls.Player.Attack.started += Attack;
            _controls.Player.Dash.performed += Dash;
            _controls.Player.Dash.started += Dash;
            _controls.Player.Next.started += NextWeapon;
            _controls.Player.Previous.started += PreviousWeapon;
            _controls.Player.ThrowExplosive.started += ThrowExplosive;
            _controls.Player.SwitchExplosive.started += SwitchExplosive;
            _controls.Player.Interact.started += Interact;
            _controls.UI.Enable();
            _controls.UI.Menu.started += ShowMenuUI;
            _controls.UI.Inventory.started += ShowInventory;
            _controls.UI.Close.started += CancelUI;
            _controls.UI.Continue.started += Continue;

        }

        private void Continue(InputAction.CallbackContext obj)
        {
            OnContinue?.Invoke();
        }

        private void Interact(InputAction.CallbackContext obj)
        {
            OnInteract?.Invoke();
        }

        private void SwitchExplosive(InputAction.CallbackContext obj)
        {
            OnSwitchExplosive?.Invoke();
        }

        private void ThrowExplosive(InputAction.CallbackContext obj)
        {
            OnThrowExplosive?.Invoke();
        }


        private void PreviousWeapon(InputAction.CallbackContext context)
        {
            OnPreviousWeapon?.Invoke();
        }

        private void NextWeapon(InputAction.CallbackContext context)
        {
            OnNextWeapon?.Invoke();
        }

        private void CancelUI(InputAction.CallbackContext obj)
        {
            OnCancel?.Invoke();
        }

        private void ShowInventory(InputAction.CallbackContext obj)
        {
            OnShowInventory?.Invoke();
        }

        private void ShowMenuUI(InputAction.CallbackContext obj)
        {
            OnShowUI?.Invoke();
        }

        private void OnDisable()
        {
            _controls.Player.Move.performed -= Move;
            _controls.Player.Move.canceled -= Move;
            _controls.Player.LookAtCursor.performed -= Rotate;
            _controls.Player.LookAtCursor.canceled -= Rotate;
            _controls.Player.LookStickDirection.performed -= Rotate;
            _controls.Player.LookStickDirection.canceled -= Rotate;
            _controls.Player.Attack.started -= Attack;
            _controls.Player.Dash.performed -= Dash;
            _controls.Player.Dash.started -= Dash;
            _controls.Player.Next.started -= NextWeapon;
            _controls.Player.Previous.started -= PreviousWeapon;
            _controls.Player.ThrowExplosive.started -= ThrowExplosive;
            _controls.Player.SwitchExplosive.started -= SwitchExplosive;
            _controls.Player.Interact.started -= Interact;
            _controls.Player.Disable();
            _controls.UI.Menu.started -= ShowMenuUI;
            _controls.UI.Inventory.started -= ShowInventory;
            _controls.UI.Close.started -= CancelUI;
            _controls.UI.Continue.started -= Continue;
            _controls.UI.Disable();
            
        }
        private void Rotate(InputAction.CallbackContext context)
        {
            OnRotate?.Invoke(context.ReadValue<Vector2>());
            CheckDevice(context);
        }
        private void Move(InputAction.CallbackContext context)
        { 
            OnMove?.Invoke(context.ReadValue<Vector2>());
            CheckDevice(context);
        }
        
        private void Dash(InputAction.CallbackContext context)
        {
            OnDash?.Invoke();
            CheckDevice(context);
        }

        private void Attack(InputAction.CallbackContext context)
        {
            OnAttack?.Invoke();
            CheckDevice(context);
        }
        
        private void CheckDevice(InputAction.CallbackContext context)
        {
            InputDevice device = context.control.device;
            if (device != _currentDevice)
            {
                _currentDevice= device;
                if (_currentDevice.name.Contains("Keyboard") || _currentDevice.name.Contains("Mouse"))
                {
                    _device = Device.KeyboardAndMouse;
                }
                else if (_currentDevice.name.Contains("Controller"))
                {
                    _device = Device.Controller;
                }
                else
                {
                    _device = Device.Other;
                }
                OnDeviceChange?.Invoke(_device);
            }
        }
    }

    public enum Device
    {
        KeyboardAndMouse,
        Controller,
        Other
    }
}
