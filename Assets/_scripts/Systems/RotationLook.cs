using _scripts.Core;
using _scripts.Player;
using _scritps.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace _scripts.Systems
{
    public class RotationLook: Base<IRotationController>

    {
        private bool _mouseIsUsed;
        Camera _mainCamera;
        private Vector2 _objetiveDirection;
        
        private Device _device;
        protected override void Awake()
        {
            base.Awake();
            _mainCamera = Camera.main;
        }

        private void OnEnable()
        {
            SystemMediator.OnRotate += Rotate;
            SystemMediator.OnDeviceChanged += Devicechange;
        }


        private void Devicechange(Device device)
        {
            _device = device;
        }

        private void Rotate(Vector2 direction)
        {
            _objetiveDirection = direction;
        }

        private void Update()
        {
            Vector3 directionToLook = Vector3.zero;
            if (_device == Device.KeyboardAndMouse)
            {
                Plane groundPlane = new Plane(Vector3.up, SystemMediator.BodyTransform.position);
                Ray cameraRay = Camera.main.ScreenPointToRay(_objetiveDirection);
                if (groundPlane.Raycast(cameraRay, out float rayDistance))
                {
                    Vector3 worldPoint = cameraRay.GetPoint(rayDistance);
                    directionToLook = worldPoint - SystemMediator.BodyTransform.position;
                    directionToLook.y = 0f;
                }
            }
            else
            {
                directionToLook = new Vector3( _objetiveDirection.x, 0, _objetiveDirection.y );
            }
            if (directionToLook != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToLook);
                SystemMediator.BodyTransform.rotation = Quaternion.Slerp(SystemMediator.BodyTransform.rotation, targetRotation,
                                                        Time.deltaTime * SystemMediator.rotationSpeed);
                SystemMediator.CurrentLookDirection = directionToLook.normalized;
            }
        }

        private void OnDisable()
        {
            SystemMediator.OnRotate -= Rotate;
            SystemMediator.OnDeviceChanged -= Devicechange;
        }

    }
}