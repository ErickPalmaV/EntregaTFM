using _scripts.Player;
using _scripts.Weapons;
using Enemy;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SO_GameManager", menuName = "Scriptable Objects/SO_GameManager")]
public class SO_GameManager : ScriptableObject
{
    public Main player;

    [NonSerialized]
    private int coinsCollected=0;
    public string [] scenesToLoad;

    public int CoinsCollected { get => coinsCollected; set => coinsCollected = value; }
    public string[] ScenesToLoad { get => scenesToLoad; set => scenesToLoad = value; }

    //Events
    public event Action<int, Transform> OnPlayerHit;
    public event Action <Weapon>OnChangeWeapon;
    public event Action OnChangeWeaponSecondary;
    public event Action OnChangeWeaponUpgrade;
    public event Action <int>OnShootWeapon;
    public event Action OnShootWeaponSecondary;
    public event Action<int> OnCoinCollected;
    public event Action<string, string, Sprite> OnShowMessage;
    public event Action OnPlayerDead;
    public event Action<int, Transform, Color> OnShowFeedback;
    public event Action OnPauseGame;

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

    public void ChangeWeapon(Weapon weapon)
    {
        OnChangeWeapon?.Invoke(weapon);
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
                ShowMessage(item.NameItem, item.DescriptionItem, item.SpriteItem);
                break;
            case TypeItem.Health:
                player.TakeHeal(item.ValueItem);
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

    public void PlayerDead()
    {
        OnPlayerDead?.Invoke();
        SetPlayerValues();
    }

    public void ResetGame()
    {
        coinsCollected = 0;
        player.CurrentHealth = player.PlayerData.maxHealth;

    }


    public void PauseGame()
    {
        OnPauseGame?.Invoke();
    }


    public void SetPlayerValues()
    {
        //Set player values
        player.CurrentHealth = player.MaxHealth;
        player.gameObject.transform.position = player.InitPosition;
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

    public void ClearAllGameObjects()
    {
        Cowbomb[] c = FindObjectsByType<Cowbomb>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        Projectile[] p = FindObjectsByType<Projectile>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        
        foreach(Cowbomb cow in c)
        {
            Destroy(cow.gameObject);
        }
    }

}
