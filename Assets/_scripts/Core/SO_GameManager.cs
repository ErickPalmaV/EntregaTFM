using _scripts.Player;
using NUnit.Framework.Internal.Filters;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SO_GameManager", menuName = "Scriptable Objects/SO_GameManager")]
public class SO_GameManager : ScriptableObject
{
    public Main player;

    [NonSerialized]
    private int coinsCollected=0;

    public int CoinsCollected { get => coinsCollected; set => coinsCollected = value; }

    //Events
    public event Action<int, Transform> OnPlayerHit;
    public event Action OnChangeWeapon;
    public event Action OnChangeWeaponSecondary;
    public event Action OnChangeWeaponUpgrade;
    public event Action <int>OnShootWeapon;
    public event Action OnShootWeaponSecondary;
    public event Action<int> OnCoinCollected;
    public event Action<string, string, Sprite> OnShowMessage;
    public event Action OnPlayerDead;
    public event Action<int, Transform, Color> OnShowFeedback;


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

    public void SetPlayerValues()
    {
        //Set player values
        player.CurrentHealth = player.MaxHealth;
        player.gameObject.transform.position = player.InitPosition;
    }

}
