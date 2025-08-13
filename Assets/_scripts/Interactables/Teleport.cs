using _scripts.Systems;
using UnityEngine;

namespace _scripts.Interactables
{
    public class Teleport : MonoBehaviour, IInteractable
    {
        [SerializeField] private SO_GameManager gameManager;

        public bool IsInteracting { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        public bool CanInteract()
        {
            return true;
        }

        public void Interact()
        {
            if (CanInteract())
            {
                //Go Home or next level....
                Debug.Log("Go Home or next level....");
            }
        }
    }
}
