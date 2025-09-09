using _scripts.Weapons;
using NUnit.Framework.Interfaces;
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
        //[SerializeField]
        //private WeaponData weaponData;
        [SerializeField]
        private SO_Item itemData;

        private UIItemPanel itemPanel;

        public UIItemPanel ItemPanel { get => itemPanel; set => itemPanel = value; }
        public Image ItemImg { get => itemImg; set => itemImg = value; }
        //public WeaponData WeaponData { get => weaponData; set => weaponData = value; }
        public TMP_Text ItemQty { get => itemQty; set => itemQty = value; }
        public SO_Item ItemData { get => itemData; set => itemData = value; }
        public TMP_Text ItemName { get => itemName; set => itemName = value; }

        private void OnEnable()
        {
            itemPanel = FindFirstObjectByType<UIItemPanel>(FindObjectsInactive.Include);
            OnInit();
        }

        private void OnInit()
        {
            switch (itemData.TypeItem)
            {
                case TypeItem.Weapon:
                    itemName.text = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.weaponName;
                    itemImg.sprite = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.weaponIcon;
                    itemQty.text = "x" + Random.Range(1, 20).ToString();
                    break;

                case TypeItem.Explosive:
                    itemName.text = itemData.PrefabItem.GetComponent<Explosive>().SoExplosiveData.explosiveName;
                    itemImg.sprite = itemData.PrefabItem.GetComponent<Explosive>().SoExplosiveData.explosiveIcon;
                    itemQty.text = "x" + Random.Range(1, 20).ToString();
                    break;

                case TypeItem.Collectable:
                    itemName.text = itemData.NameItem;
                    itemImg.sprite = itemData.SpriteItem;
                    itemQty.text = "";
                    break;
            }



        }
        public void OnClick()
        {
            SoundManager.Instance.PlayClickUI();
            itemPanel.gameObject.SetActive(true);
            itemPanel.ClearItemPanel();
            switch (itemData.TypeItem)
            {
                case TypeItem.Weapon:

                    itemPanel.ItemName.text = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.weaponName.ToString();
                    itemPanel.ItemDescription.text = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.weaponDescription.ToString();
                    itemPanel.ItemImg.sprite = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.weaponIcon;

                    for (int i = 0; i < itemData.PrefabItem.GetComponent<Weapon>().WeaponData.GetType().GetProperties().Length; i++)
                    {
                        if (i < itemPanel.ItemParameters.Length)
                        {
                            itemPanel.ItemParameters[i].FeatureName.text = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.GetType().GetProperties()[i].Name.ToString();
                            itemPanel.ItemParameters[i].FeatureDesc.text = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.GetType().GetProperties()[i].GetValue(itemData.PrefabItem.GetComponent<Weapon>().WeaponData, null).ToString();
                        }
                    }
                    break;

                case TypeItem.Collectable:

                    itemPanel.ItemName.text = itemData.NameItem;
                    itemPanel.ItemDescription.text = itemData.DescriptionItem;
                    itemPanel.ItemImg.sprite = itemData.SpriteItem;
                    /*
                    for (int i = 0; i < itemData.PrefabItem.GetComponent<Weapon>().WeaponData.GetType().GetProperties().Length; i++)
                    {
                        if (i < itemPanel.ItemParameters.Length)
                        {
                            itemPanel.ItemParameters[i].FeatureName.text = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.GetType().GetProperties()[i].Name.ToString();
                            itemPanel.ItemParameters[i].FeatureDesc.text = itemData.PrefabItem.GetComponent<Weapon>().WeaponData.GetType().GetProperties()[i].GetValue(itemData.PrefabItem.GetComponent<Weapon>().WeaponData, null).ToString();
                        }
                    }
                    */
                    break;


            }
        }
    }
}