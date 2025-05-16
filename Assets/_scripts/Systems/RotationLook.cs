using _scritps.Systems;
using UnityEngine;


namespace _scripts.Systems
{
    public class RotationLook: Base<IRotationController>

    {
        [SerializeField]private float rotationSpeed = 10.0f;
        private bool _mouseIsUsed;
        Camera _mainCamera;
        private Vector2 _objetiveDirection;
        private Transform _bodyToRotate;
        protected override void Awake()
        {
            base.Awake();
            _mainCamera = Camera.main;
        }

        private void OnEnable()
        {
            _bodyToRotate = SystemMediator.BodyTransform;
            SystemMediator.OnRotate += Rotate;
        }

        private void Rotate(Vector2 direction, bool mouseIsUsed)
        {
            _objetiveDirection = direction;
            _mouseIsUsed = mouseIsUsed;
        }

        private void Update()
        {
            Vector3 directionToLook = Vector3.zero;
            if (_mouseIsUsed)
            {
                Plane groundPlane = new Plane(Vector3.up, _bodyToRotate.position);
                Ray cameraRay = _mainCamera.ScreenPointToRay(_objetiveDirection);
                if (groundPlane.Raycast(cameraRay, out float rayDistance))
                {
                    Vector3 worldPoint = cameraRay.GetPoint(rayDistance);
                    directionToLook = worldPoint - _bodyToRotate.position;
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
                _bodyToRotate.rotation = Quaternion.Slerp(_bodyToRotate.rotation, targetRotation,
                                                        Time.deltaTime * rotationSpeed);
            }
        }
    }
}