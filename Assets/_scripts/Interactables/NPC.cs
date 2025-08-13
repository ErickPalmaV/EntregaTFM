using _scripts.Core;
using _scripts.Systems;
using UnityEngine;
using UnityEngine.Rendering;

namespace _scripts.Interactables
{
    public class NPC : MonoBehaviour, IInteractable
    {
        private DialogueSystem _dialogueSystem;
        [SerializeField]
        private SO_GameManager _gameManager;
        [SerializeField]
        private Sprite _img;
        [SerializeField]
        private InputManager _inputManager;
        private bool isInteracting=false;
        public bool IsInteracting { get => isInteracting; set => isInteracting=value; }

        private void OnEnable()
        {
            _inputManager.OnContinue += ShowNextPhrase;
            _inputManager.OnCancel += HideDialog;
        }

        private void HideDialog()
        {
            IsInteracting = false;
            _dialogueSystem.CurrentIndex = -1;
        }

        public bool CanInteract()
        {
            return true;
        }

        public void Interact()
        {
            if (CanInteract() && _dialogueSystem.CurrentIndex==-1 && !IsInteracting)
            {
                IsInteracting = true;
                _dialogueSystem.CurrentPhrase = "";
                _dialogueSystem.NextPhrase();
                _gameManager.ShowMessage("Tutorial", _dialogueSystem.CurrentPhrase, _img);
            }
        }
        
        public void Show()
        {
            //Set animation & VFX
            Debug.LogWarning("I'm NPC, Im showing");
        }

        private void ShowNextPhrase()
        {
            if (_dialogueSystem.CurrentIndex != -1)
            {
                _dialogueSystem.CurrentPhrase = "";
                _dialogueSystem.NextPhrase();
                _gameManager.ContinueDialogue(_dialogueSystem.CurrentPhrase);
            }
            else
            {
                if (!_dialogueSystem.CurrentPhrase.Equals(" "))
                {
                    _dialogueSystem.CurrentPhrase = " ";
                    _gameManager.ShowMessage("Tutorial", _dialogueSystem.CurrentPhrase, _img);
                    IsInteracting=false;
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if(other.TryGetComponent(out DialogueSystem dialogue))
            {
                _dialogueSystem = dialogue;
            }
        }

        private void OnDisable()
        {
            _inputManager.OnContinue -= ShowNextPhrase;
            _inputManager.OnCancel -= HideDialog;
        }
    }
}
