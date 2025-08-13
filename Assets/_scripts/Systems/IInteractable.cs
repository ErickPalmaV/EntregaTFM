using UnityEngine;

namespace _scripts.Systems
{
    public interface IInteractable
    {
        public void Interact();
        public bool CanInteract();
        public bool IsInteracting { get; set; }
    }

}