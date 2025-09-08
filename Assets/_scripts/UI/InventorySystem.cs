using _scripts.Player;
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
        private List<SO_Item> soItems;




        private void AddItem(SO_Item soItem)
        {
            //UIItem uiItem= ;
            //uiItems.Add(uiItem);
            soItems.Add(soItem);

        }

        private void UseItem()
        {

        }

        private void ClearItems()
        {
            uiItems.Clear();

        }



        
    }
}