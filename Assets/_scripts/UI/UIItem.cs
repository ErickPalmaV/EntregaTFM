using _scripts.Weapons;
using TMPro;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.UI;

namespace _scripts.UI
{
    public class UIItem : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text itemName;
        [SerializeField]
        private Image itemImg;
        [SerializeField]
        private TMP_Text itemQty;
        [SerializeField]
        private WeaponData weaponData;
        private UIItemPanel itemPanel;

        public UIItemPanel ItemPanel { get => itemPanel; set => itemPanel = value; }
        public Image ItemImg { get => itemImg; set => itemImg = value; }
        public WeaponData WeaponData { get => weaponData; set => weaponData = value; }
        public TMP_Text ItemQty { get => itemQty; set => itemQty = value; }

        private void Start()
        {
            itemPanel = FindFirstObjectByType<UIItemPanel>();
            OnInit();
        }

        private void OnInit()
        {
            itemName.text = weaponData.weaponName;
            itemImg.sprite = weaponData.weaponIcon;
            itemQty.text = "x" + Random.Range(1, 20).ToString();
        }
        public void OnClick()
        {
            itemPanel.ItemName.text = weaponData.weaponName.ToString();
            itemPanel.ItemDescription.text = weaponData.weaponDescription.ToString();
            itemPanel.ItemImg.sprite = weaponData.weaponIcon;

            for (int i = 0; i < weaponData.GetType().GetProperties().Length; i++)
            {
                if (i < itemPanel.ItemParameters.Length)
                {
                    itemPanel.ItemParameters[i].FeatureName.text = weaponData.GetType().GetProperties()[i].Name.ToString();
                    itemPanel.ItemParameters[i].FeatureDesc.text = weaponData.GetType().GetProperties()[i].GetValue(weaponData, null).ToString();
                }
            }
        }
    }
}