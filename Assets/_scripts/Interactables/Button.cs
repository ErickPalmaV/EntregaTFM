using _scripts.Systems;
using System;
using UnityEngine;

namespace _scripts.Interactables
{
    public class Button : MonoBehaviour, IInteractable
    {
        [SerializeField] private bool isPressed;
        [SerializeField] private bool canPress = false;

        public bool IsInteracting { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public event Action OnPress;

        public bool CanInteract()
        {
            return canPress;
        }

        public void Interact()
        {
            if (canPress)
            {
                Press();
                isPressed = true;
                SoundManager.Instance.PlayPressButton();
            }
        }

        public void Press()
        {
            OnPress?.Invoke();
        }
    }
}
