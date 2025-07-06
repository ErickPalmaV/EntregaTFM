using _scripts.Core;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{

    [SerializeField]
    private Canvas canvas;
    [SerializeField]
    
    //Screens
    private List<GameObject> screens;
    [SerializeField]
    private List<Transform> layouts;
    [SerializeField]
    private Slider brightness;

    //HUD
    [SerializeField]
    private GameObject hud;
    [SerializeField]
    private Slider health;
    [SerializeField]
    private Image imgWeapon, imgSecondaryWeapon;
    [SerializeField]
    private List<Sprite> imgWeapons, imgSecondaryWeapons;
    [SerializeField]
    private TMP_Text numBullets, numSecondaryWeapon;
    [SerializeField]
    private List<GameObject> turretBullets, turretSecondaryWeapons, turretUpgradeWeapon;
    private int currentTurretBullet;
    private int currentTurretSWeapon;
    private int currentTurretUpgradeWeapon;

    [SerializeField]
    private GameObject messagePanel;

    [SerializeField]
    private TMP_Text numCoins;

    [SerializeField]
    private UIFeedbackItem FeedbackPrefab;

    
    [SerializeField]
    private InputManager inputManager;

    private bool isPaused = false;

    //Events
    public event Action <int>OnPlayerHit;
    public event Action OnChangeWeapon;
    public event Action OnChangeWeaponSecondary;
    public event Action OnChangeWeaponUpgrade;
    public event Action OnShootWeapon;
    public event Action OnShootWeaponSecondary;
    public event Action <int>OnCoinCollected;

    //For testing
    private int weaponIndex = 0;
    private int coinsC = 0;
    [SerializeField]
    private int bulletsC = 200;
    [SerializeField]
    private int bulletsSecondaryC = 3;

    //Anim
    private Animator animHud;

    private void OnEnable()
    {
        inputManager.OnShowUI += ShowUI;
        inputManager.OnShowInventory += ShowInventory;
        OnPlayerHit += PlayerHit;
    }

    private void ShowInventory()
    {
        ShowScreenByName("Inventory");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animHud = hud.GetComponent<Animator>();
        ShowScreenByName("MainScreen");
    }


    //Functions to Events

    private void PlayerHit(int value)
    {
        health.value+= value * 0.01f;
        UIFeedbackItem fb= Instantiate(FeedbackPrefab,transform.position, Quaternion.identity);
        fb.Value = value;
        animHud.SetTrigger("Health");
    }

    private void ChangeWeapon(int index)
    {
        imgWeapon.sprite = imgWeapons[index];
        animHud.SetTrigger("WeaponHolder");
    }

    private void ChangeSecondaryWeapon(int index)
    {
        for(int i = 0; i < turretSecondaryWeapons.Count; i++)
        {
            turretSecondaryWeapons[i].GetComponent<Image>().sprite = imgSecondaryWeapons[index];
        }
    }

    private void ShootWeapon(int bullets)
    {
        bulletsC-=bullets;
        numBullets.text= "x "+bulletsC.ToString();
        turretBullets[currentTurretBullet].SetActive(false);

        if (currentTurretBullet == turretBullets.Count - 1)
        {
            for (int i = 0; i < turretBullets.Count; i++)
            {
                turretBullets[i].SetActive(true);
                currentTurretBullet = -1;
            }
        }
        currentTurretBullet++;
    }

    private void ShootWeaponSecondary(int bullets)
    {
        bulletsSecondaryC=-bullets;
        turretSecondaryWeapons[currentTurretSWeapon].SetActive(false);
        
        if (currentTurretSWeapon == turretSecondaryWeapons.Count - 1)
        {
            for (int i = 0; i < turretSecondaryWeapons.Count; i++)
            {
                turretSecondaryWeapons[i].SetActive(true);
                currentTurretSWeapon = -1;
            }

        }
        currentTurretSWeapon++;
    }

    private void UpgradeWeapon(int bullets)
    {
        turretUpgradeWeapon[currentTurretUpgradeWeapon].SetActive(true);
        if (currentTurretUpgradeWeapon == turretUpgradeWeapon.Count - 1)
        {
            for (int i = 0; i < turretUpgradeWeapon.Count; i++)
            {
                turretUpgradeWeapon[i].SetActive(false);
                currentTurretUpgradeWeapon = -1;
            }
        }
        currentTurretUpgradeWeapon++;
    }

    private void ShowMessage()
    {
        messagePanel.SetActive(!messagePanel.activeSelf);
    }

    private void CoinCollected(int coins)
    {
        coinsC+=coins;
        numCoins.text = "x "+ coinsC.ToString();
        animHud.SetTrigger("ScoreImage");
    }

    private void ShowUI()
    {
        isPaused = !isPaused;
        ShowScreenByName("PauseScreen");
    }

    public void ChangeBrightness(float value)
    {
        //brightness
    }

    // Update is called once per frame
    void Update()
    {
        //For test purposes...
        if(Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            PlayerHit(-20);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            if (weaponIndex < imgWeapons.Count - 1)
            {
                weaponIndex++;
            }
            else
            {
                weaponIndex = 0;
            }
            ChangeWeapon(weaponIndex);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (weaponIndex < imgSecondaryWeapons.Count - 1)
            {
                weaponIndex++;
            }
            else
            {
                weaponIndex = 0;
            }
            ChangeSecondaryWeapon(weaponIndex);
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            CoinCollected(1);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            ShootWeapon(1);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            ShootWeaponSecondary(1);
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            UpgradeWeapon(1);
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            ShowMessage();
        }


    }

    public void ShowScreenByName(string name)
    {
        GameObject screen = screens.Find(x => x.gameObject.name.Contains(name));
        screen.SetActive(!screen.activeSelf);
        for (int i = 0; i < screens.Count; i++)
        {
            if (!screens[i].Equals(screen))
            screens[i].SetActive(false);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackNewGame()
    {
        if (isPaused)
        {
            ShowScreenByName("PauseScreen");
        }
        else
        {
            ShowScreenByName("MainScreen");
        }
    }

    private void OnDisable()
    {
        inputManager.OnShowUI -= ShowUI;
        inputManager.OnShowInventory -= ShowInventory;
        OnPlayerHit -= PlayerHit;
    }

}
