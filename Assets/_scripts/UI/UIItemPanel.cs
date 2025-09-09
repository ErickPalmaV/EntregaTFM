using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace _scripts.UI
{
    public class UIItemPanel : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text itemName;
        [SerializeField]
        private UIDescItem[] itemParameters;
        [SerializeField]
        private TMP_Text itemDescription;
        [SerializeField]
        private Image itemImg;


        public TMP_Text ItemName { get => itemName; set => itemName = value; }
        public TMP_Text ItemDescription { get => itemDescription; set => itemDescription = value; }
        public Image ItemImg { get => itemImg; set => itemImg = value; }
        public UIDescItem[] ItemParameters { get => itemParameters; set => itemParameters = value; }



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            SetValues();
        }


        private void SetValues()
        {


        }

        public void ClearItemPanel()
        {
            itemName.text = "";
            itemImg.sprite = null;
            itemDescription.text = "";

            for (int i = 0; i < itemParameters.Length; i++)
            {
                itemParameters[i].FeatureName.text = "";
                itemParameters[i].FeatureDesc.text = "";
            }
        }

    }
}

