using _scripts.Player;
using _scripts.UI;
using _scripts.Weapons;
using Enemy;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SO_GameManager", menuName = "Scriptable Objects/SO_GameManager")]
public class SO_GameManager : ScriptableObject
{
    public Main player;

    [SerializeField]
    private int coinsCollected=0;
    public List<string> scenesToLoad;
    [SerializeField]
    private InventorySystem inventorySystem;

    //Values to save provisionaly
    [SerializeField]
    private GameObject [] weapons;


    

    public int CoinsCollected { get => coinsCollected; set => coinsCollected = value; }
    public List<string> ScenesToLoad { get => scenesToLoad; set => scenesToLoad = value; }
    public InventorySystem InventorySystem { get => inventorySystem; set => inventorySystem = value; }
    public GameObject[] Weapons { get => weapons; set => weapons = value; }

    //Events
    public event Action<int, Transform> OnPlayerHit;
    public event Action <Weapon>OnChangeWeapon;
    public event Action <Explosive>OnChangeWeaponSecondary;
    public event Action OnChangeWeaponUpgrade;
    public event Action <int>OnShootWeapon;
    public event Action <int>OnShootWeaponSecondary;
    public event Action<int> OnCoinCollected;
    public event Action<string, string, Sprite> OnShowMessage;
    public event Action OnPlayerDead;
    public event Action<int, Transform, Color> OnShowFeedback;
    public event Action OnPauseGame;
    public event Action<float> OnDash;
    public event Action <List<GameObject>>OnSetSecondaryWeapons;
    public event Action <string, Sprite>OnContinue;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        Scene currentScene = SceneManager.GetActiveScene();

        if (currentScene.name.Equals("UI"))
        {
            SetInitScenes();
        }

        //Set explosives
        if (player != null )
        {
            ExplosiveManager explosiveManager = player.GetComponent<ExplosiveManager>();
            if (explosiveManager != null && explosiveManager.Explosives != null)
            {
                SetSecondaryWeapons(player.GetComponent<ExplosiveManager>().Explosives.ToList());
            }

            switch (arg0.name)
            {
                case "Tutorial":
                    coinsCollected = 0;
                    SetPlayerValues();
                    player.Weapon = null;
                    player.GetComponent<WeaponManager>().ClearAllWeapons();
                    
                    break;
                case "Nivel de Prueba":
                    player.SetAllWeapons();
                    coinsCollected--;
                    CoinCollected();
                    ClearAllGameObjects();
                    break;
            }

        }
    }

    private void SetInitScenes()
    {
        scenesToLoad.Clear();
        Dictionary<string, bool> scenes = new Dictionary<string, bool>();
        scenes.Add("Main", true);
        scenes.Add("Tutorial", true);
        ModifyScenesToLoad(scenes);
    }

    public Transform GetPlayerPosition() {
        return player.transform;
    }

    public void PlayerDamaged(int value, Transform transform)
    {
        OnPlayerHit?.Invoke(-value, transform);
    }

    public void PlayerHealed(int value, Transform transform)
    {
        OnPlayerHit?.Invoke(value, transform);
    }

    public void PlayerShoot(int currentBullets)
    {
        OnShootWeapon?.Invoke(currentBullets);
    }

    public void PlayerShootSecondary(int currentGranades)
    {
        OnShootWeaponSecondary?.Invoke(currentGranades);
    }

    public void PlayerDash(float coolDown)
    {
        OnDash?.Invoke(coolDown);
    }

    public void ChangeWeapon(Weapon weapon)
    {
        OnChangeWeapon?.Invoke(weapon);
    }

    public void ChangeWeaponSecondary(Explosive explosive)
    {
        OnChangeWeaponSecondary?.Invoke(explosive);
    }

    public void SetSecondaryWeapons(List<GameObject> explosives)
    {
        OnSetSecondaryWeapons?.Invoke(explosives);
    }

    public void CoinCollected()
    {
        coinsCollected++;
        OnCoinCollected?.Invoke(coinsCollected);
    }

    public void CollectableCollected(SO_Item item)//
    {
        switch (item.TypeItem)
        {
            case TypeItem.Collectable:
                PlayerCanShoot(false);
                ShowMessage(item.NameItem, item.DescriptionItem, item.SpriteItem);
                SoundManager.Instance.PlayCollectSound();
                inventorySystem.AddItem(item);
                break;
            case TypeItem.Health:
                player.TakeHeal(item.ValueItem);
                SoundManager.Instance.PlayCollectSound();
                break;
            case TypeItem.Explosive:
                ExplosiveManager explosiveManager = player.GetComponent<ExplosiveManager>();
                explosiveManager.AddExplosive(item.PrefabItem);
                SetSecondaryWeapons(explosiveManager.Explosives.ToList());
                SoundManager.Instance.PlayPickUpWeaponExplosive();
                break;
            case TypeItem.Weapon:
                player.SetWeapon(item.PrefabItem);
                SoundManager.Instance.PlayPickUpWeaponExplosive();
                inventorySystem.AddItem(item);
                break;
        }
    }

    public void ShowMessage(string title, string msg, Sprite img)
    {
        OnShowMessage?.Invoke(title, msg, img);
    }

    public void ShowFeedback(int value, Transform parent, Color color)
    {
        OnShowFeedback?.Invoke(value, parent, color);
    }

    public void ContinueDialogue(string msg, Sprite img = null)
    {
        OnContinue?.Invoke(msg, img);
    }

    public void PlayerDead()
    {
        OnPlayerDead?.Invoke();
        SetPlayerValues();
    }

    public void ResetGame()
    {
        //coinsCollected = 0;
        player.CurrentHealth = player.PlayerData.maxHealth;
    }


    public void PauseGame()
    {
        OnPauseGame?.Invoke();
    }

    public void PlayerCanShoot(bool canShoot)
    {
        player.CanShoot = canShoot;
    }

    public void SetPlayerValues()
    {
        //Set player values
        player.CurrentHealth = player.MaxHealth;
        player.gameObject.transform.position = player.InitPosition;
        PlayerCanShoot(true);
        Debug.LogWarning("SetPlayerValues()");
    }

    public List<Scene> GetActiveScenes()
    {
        List<Scene> scenes = new List<Scene>();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            scenes.Add(SceneManager.GetSceneAt(i));
        }
        return scenes;
    }

    public void ModifyScenesToLoad(Dictionary<string, bool> actualScenes)
    {
        foreach(KeyValuePair<string,bool> scene in actualScenes)
        {
            if (scene.Value)
            {
                if (!scenesToLoad.Exists(x => x.Equals(scene.Key))) { 
                    scenesToLoad.Add(scene.Key);
                }
            }
            else
            {
                scenesToLoad.Remove(scene.Key);
            }
        }
    }



    public void ClearAllGameObjects()
    {
        //EnemyBase[] enemies = FindObjectsByType<EnemyBase>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        //Projectile[] p = FindObjectsByType<Projectile>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        Cowbomb[] c = FindObjectsByType<Cowbomb>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        PieNamite[] p = FindObjectsByType<PieNamite>(FindObjectsInactive.Include,FindObjectsSortMode.None);

        foreach (Cowbomb cow in c)
        {
            Destroy(cow.gameObject);
        }

        foreach (PieNamite pie in p)
        {
            Destroy(pie.gameObject);
        }
        Resources.UnloadUnusedAssets();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

}
