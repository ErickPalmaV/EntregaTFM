using System;
using UnityEngine;

namespace _scripts.Weapons
{
    public class WeaponManager : MonoBehaviour
    {
        [SerializeField] private Weapon[] weapons = new Weapon[4];
        [SerializeField] private Transform playerBody;
        private int selectedWeaponIndex = 0;

        public Weapon[] Weapons { get => weapons; set => weapons = value; }

        public void SetInitWeapon()
        {
           for (int i = 0; i < weapons.Length; i++)
           {
               if (weapons[i] != null)
               {
                   if (i != selectedWeaponIndex)
                   {
                       weapons[i].gameObject.SetActive(false);
                   }
                   else
                   {
                       weapons[i].gameObject.SetActive(true);
                   }
               }
           } 
        }

        public void ClearAllWeapons()
        {
            for (int i = 0; i < weapons.Length; i++)
            {
                try
                {
                    weapons[i].gameObject.SetActive(false);
                }
                catch (Exception ex)
                {
                    Debug.Log("Weapon not found for deactivation in: " + i);
                    Debug.Log(ex.Message);
                }
            }
        }


        public Weapon SetWeaponSlot(GameObject weapon)
        {
            weapon = Instantiate(weapon, playerBody);
            weapon.SetActive(true);
            Debug.Log("Instantiated: " + weapon.name + ", Active: " + weapon.activeSelf);
            Debug.Log("activeInHierarchy: " + weapon.activeInHierarchy);
            try
            {
                for (int i = 0; i < weapons.Length; i++)
                {
                    if (weapons[i] == null)
                    {
                        weapons[i] = weapon.GetComponent<Weapon>();
                        selectedWeaponIndex = i;
                        return GetWeapon(i);
                    }
                }
                Debug.Log("Weapon manager is full.");
            }
            catch (System.IndexOutOfRangeException ex)
            {
                Debug.Log("Weapon manager only supports 4 slots.");
                Debug.Log(ex.Message);
            }
            return null;
        }

        public Weapon GetNextWeapon()
        {
            try
            {
                int nextIndex = (selectedWeaponIndex + 1) % (weapons.Length - 1);
                Debug.Log(nextIndex);
                return GetWeapon(nextIndex);
            }
            catch (System.IndexOutOfRangeException ex)
            {
                Debug.Log("Weapon manager only supports 4 slots.");
                Debug.Log(ex.Message);
            }
            return null;
        }

        public Weapon GetPreviousWeapon()
        {
            try
            {
                int previousIndex = (selectedWeaponIndex - 1) % (weapons.Length - 1);
                if (previousIndex < 0)
                {
                    previousIndex = weapons.Length - 1;
                }
                Debug.Log(previousIndex);
                return GetWeapon(previousIndex);
            }
            catch (System.IndexOutOfRangeException ex)
            {
                Debug.Log("Weapon manager only supports 4 slots.");
                Debug.Log(ex.Message);
            }
            return null;
        }

        public Weapon GetWeapon(int index)
        {
            Weapon weapon = null;
            try
            {
                weapon = weapons[index];
            }
            catch (System.IndexOutOfRangeException ex)
            {
                Debug.Log("Weapon manager only supports 4 slots.");
                Debug.Log(ex.Message);
            }
            
            Weapon oldWeapon = weapons[selectedWeaponIndex];
            if (weapon != null)
            {
                if (oldWeapon != null) { oldWeapon.gameObject.SetActive(false); }
                selectedWeaponIndex = index;
                weapon.gameObject.SetActive(true);
                return weapon;
            }
            Debug.Log(string.Format("No weapon was found on slot {0}.", index + 1));
            return oldWeapon;
        }
    }
}