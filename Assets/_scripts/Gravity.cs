using _scritps.Core;
using UnityEngine;

namespace _scripts
{
    public class Gravity : MonoBehaviour
    {
        CharacterController _characterController;
        Vector3 _verticalDirection;

        private void Start()
        {
            _characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            ApplyGravity();
        }
        private void ApplyGravity()
        {
            _characterController.Move(_verticalDirection * Time.deltaTime);
            _verticalDirection.y += CoreSystem.Instance.GetGravity() * Time.deltaTime;
        }
    }
}
