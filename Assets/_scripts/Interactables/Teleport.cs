using _scripts.Systems;
using _scripts.UI;
using System.Collections;
using System.Collections.Generic;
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
                Debug.LogWarning("Go Home or next level....");

                Dictionary<string, bool> scenes = new Dictionary<string, bool>();
                scenes.Add("Nivel de Prueba", true);
                scenes.Add("Tutorial", false);
                gameManager.ModifyScenesToLoad(scenes);

                FindFirstObjectByType<CanvasManager>().StartGame();

            }
        }

    }
}
