using UnityEngine;

namespace _scripts.Interactables
{
    [System.Serializable]
    public class DialogueLine
    {
        [TextArea(4, 4)][SerializeField] private string _lineMsg;
        [SerializeField] private Sprite _sprite;
        [SerializeField] private string _animTrigger;
        public string LineMsg { get => _lineMsg; set => _lineMsg = value; }
        public Sprite Sprite { get => _sprite; set => _sprite = value; }
        public string AnimTrigger { get => _animTrigger; set => _animTrigger = value; }
    }
}