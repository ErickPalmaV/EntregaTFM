using _scripts.Player;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace _scripts.UI
{
    public class InventorySystem : MonoBehaviour
    {

        [SerializeField]
        private List<UIItem> uiItems;
        [SerializeField]
        private SO_GameManager gameManager;
        [SerializeField]
        private List<SO_Item> soItems;
        [SerializeField]
        private UIItemPanel uiItemPanel;
        [SerializeField]
        private Sprite itemEmpty;
        [SerializeField]
        private List<SO_Item> currentSoItems=new List<SO_Item>();

        private void Awake()
        {
            gameManager.InventorySystem = this;
        }

        public void OnInit()
        {
            ListCollectables();
            
        }

        public void AddItem(SO_Item soItem)
        {
            soItems.Add(soItem);
        }

        public void UseItem()
        {

        }

        private void ClearAllItems()
        {
            for (int i = 0; i < uiItems.Count; i++)
            {
                uiItems[i].gameObject.SetActive(false);
                uiItems[i].ItemData = null;
            }
        }

        public void ListItems()
        {
            ClearAllItems();
            uiItemPanel.ClearItemPanel();
            for (int i = 0; i < soItems.Count; i++)
            {
                uiItems[i].ItemImg.sprite = soItems[i].SpriteItem;
                uiItems[i].ItemName.text = soItems[i].NameItem;
                uiItems[i].ItemQty.text = "";
                uiItems[i].ItemData = soItems[i];
                uiItems[i].gameObject.SetActive(true);
            }
        }

        private List<SO_Item> GetItemsByType(TypeItem typeItem)
        {
            List<SO_Item> items = new List<SO_Item>();
            for (int i = 0; i < soItems.Count; i++)
            {
                if (typeItem == soItems[i].TypeItem)
                {
                    items.Add(soItems[i]);
                }
            }

            return items;
        }

        public void ListItemsByType(TypeItem typeItem)
        {
            uiItemPanel.gameObject.SetActive(false);
            ClearAllItems();
            uiItemPanel.ClearItemPanel();
            currentSoItems.Clear();
            currentSoItems = GetItemsByType(typeItem);

            for (int i = 0; i < currentSoItems.Count; i++)
            {
                    uiItems[i].ItemImg.sprite = currentSoItems[i].SpriteItem;
                    uiItems[i].ItemName.text = currentSoItems[i].NameItem;
                    uiItems[i].ItemQty.text = "";
                    uiItems[i].ItemData = currentSoItems[i];
                    uiItems[i].gameObject.SetActive(true);
            }
        }

        public void ListWeapons()
        {
            ListItemsByType(TypeItem.Weapon);
            ClickInventory();
        }

        public void ListCollectables()
        {
            ListItemsByType(TypeItem.Collectable);
            ClickInventory();
        }

        public void ClickInventory()
        {
            SoundManager.Instance.PlayClickUI();
        }

    }
}