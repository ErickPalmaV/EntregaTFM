using TMPro;
using UnityEngine;

namespace _scripts.UI
{
    public class UIFeedbackItem : MonoBehaviour
    {
        [SerializeField]
        private int value;
        [SerializeField]
        private Color color;

        public int Value { get => value; set => this.value = value; }
        public Color Color { get => color; set => color = value; }


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            SetValue();
            Destroy(this.gameObject, 2f);
        }

        private void Update()
        {
            transform.forward = Camera.main.transform.forward;
        }

        private void SetValue()
        {
            string result;

            if (value > 0)
            {
                result = "+" + value.ToString();
            }
            else
            {
                result = value.ToString();
            }

            TMP_Text txt = GetComponentInChildren<TMP_Text>();
            txt.text = result;
            txt.color = color;
        }
    }
}
