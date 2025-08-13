using _scripts.Player;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace _scripts.Interactables
{

    public class DialogueSystem : MonoBehaviour
    {

        [SerializeField]
        private SO_GameManager gameManager;
        [SerializeField]
        private SO_Dialogue dialogue;
        [SerializeField]
        private Transform npcTransform;
        [SerializeField]
        private NPC npc;

        [SerializeField]
        private bool isTalking = false;
        private int currentIndex = -1;
        private string currentPhrase;

        private string textDialogStr;

        public string TextDialogStr { get => textDialogStr; set => textDialogStr = value; }
        public string CurrentPhrase { get => currentPhrase; set => currentPhrase = value; }
        public int CurrentIndex { get => currentIndex; set => currentIndex = value; }

        private void CompletePhrase()
        {
            StopAllCoroutines();
            currentPhrase = dialogue.DialoguesNonPlayer[currentIndex];
            isTalking = false;
        }

        public void NextPhrase()
        {
            currentIndex++;
            currentPhrase = dialogue.DialoguesNonPlayer[currentIndex] + "\nPress C to continue...".ToUpper();

            if (currentIndex+1 == dialogue.DialoguesNonPlayer.Length)
            {
                currentIndex = -1;
                //FinishDialog();
            }
            
        }

        private string GetDialogue(string[] phrases, int index)
        {
            return phrases[index];
        }

        private void FinishDialog()
        {
            textDialogStr = "";
            StopAllCoroutines();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Main player))
            {
                npc.transform.position = npcTransform.position;
                npc.transform.rotation = npcTransform.rotation;
                npc.Show();
            }
        }

    }
}