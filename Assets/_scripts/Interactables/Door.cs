using _scritps.Systems;
using System.Collections;
using UnityEngine;

namespace _scripts.Interactables
{
    public class Door : MonoBehaviour
    {
        [SerializeField] private Button button;
        private LinearMovement linearMovement;

        private void Awake()
        {
            linearMovement = GetComponent<LinearMovement>();
        }

        private void OnEnable()
        {
            if (button == null)
            {
                return;
            }
            button.OnPress += DoorOpen;
        }

        private void DoorOpen()
        {
            linearMovement.Move();
        }

        private void OnDisable()
        {
            if (button == null)
            {
                return;
            }
            button.OnPress -= DoorOpen;
        }
    }
}
