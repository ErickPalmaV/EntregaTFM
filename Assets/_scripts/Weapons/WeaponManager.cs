using UnityEngine;

namespace _scripts.Weapons
{
    public class WeaponManager : MonoBehaviour
    {
        //public static WeaponManager instance;

        [SerializeField] private Weapon[] weapons = new Weapon[4];
        private int selectedWeaponIndex = 0;

        /*
        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        */

        void Start()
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

        public void SetWeaponSlot(Weapon weapon, int index)
        {
            try
            {
                weapons[index] = weapon;
            }
            catch (System.IndexOutOfRangeException ex)
            {
                Debug.Log("Weapon manager only supports 4 slots.");
                Debug.Log(ex.Message);
            }
        }

        public Weapon GetNextWeapon()
        {
            int nextIndex = (selectedWeaponIndex + 1) % (weapons.Length - 1);
            Debug.Log(nextIndex);
            return GetWeapon(nextIndex);
        }

        public Weapon GetPreviousWeapon()
        {
            int previousIndex = (selectedWeaponIndex - 1) % (weapons.Length - 1);
            if (previousIndex < 0)
            {
                previousIndex = weapons.Length - 1;
            }
            Debug.Log(previousIndex);
            return GetWeapon(previousIndex);
        }

        private Weapon GetWeapon(int index)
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
                selectedWeaponIndex = index;
                weapon.gameObject.SetActive(true);
                oldWeapon.gameObject.SetActive(false);
                return weapon;
            }
            else
            {
                Debug.Log(string.Format("No weapon was found on slot {0}.", index + 1));
                return oldWeapon;
            }
        }
    }
}