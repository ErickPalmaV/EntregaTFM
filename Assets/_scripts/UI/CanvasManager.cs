using _scripts.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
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
    private GameObject contentMessage;
    [SerializeField]
    private TMP_Text titleText, messageText;
    [SerializeField]
    private Image messageImg;

    [SerializeField]
    private TMP_Text numCoins;

    [SerializeField]
    private UIFeedbackItem FeedbackPrefab;


    [SerializeField]
    private InputManager inputManager;
    [SerializeField]
    private SO_GameManager gameManager;
    private bool isPaused = false;

    //For testing
    private int weaponIndex = 0;
    [SerializeField]
    private int bulletsSecondaryC = 3;
    private bool showMessage = false;
    [SerializeField]
    private float waitingTimeLoad = 3f;

    //Anim
    private Animator animHud;

    private void OnEnable()
    {
        inputManager.OnShowUI += ShowUI;
        inputManager.OnShowInventory += ShowInventory;
        inputManager.OnCancel += HideMessage;

        gameManager.OnPlayerHit += PlayerHit;
        gameManager.OnShootWeapon += ShootWeapon;
        gameManager.OnCoinCollected += CoinCollected;
        gameManager.OnShowMessage += ShowMessage;
        gameManager.OnPlayerDead += PlayerDead;
        gameManager.OnShowFeedback += ShowFeedback;

    }


    private void PlayerDead()
    {
        ShowScreenByName("GameOver");
        SceneManager.UnloadSceneAsync(1, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
        ResetAllValues();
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
    private void PlayerHit(int value, Transform parent)
    {
        health.value += value * 0.01f;
        if (value > 0)
        {
            ShowFeedback(value, parent, Color.magenta);
        }
        else
        {
            ShowFeedback(value, parent, Color.red);
        }
        animHud.SetTrigger("Health");
    }

    private void ShowFeedback(int value, Transform parent, Color color)
    {
        UIFeedbackItem fb = Instantiate(FeedbackPrefab, parent.position, Quaternion.identity);
        fb.Value = value;
        fb.Color = color;
    }

    private void ChangeWeapon(int index)
    {
        imgWeapon.sprite = imgWeapons[index];
        animHud.SetTrigger("WeaponHolder");
    }

    private void ChangeSecondaryWeapon(int index)
    {
        for (int i = 0; i < turretSecondaryWeapons.Count; i++)
        {
            turretSecondaryWeapons[i].GetComponent<Image>().sprite = imgSecondaryWeapons[index];
        }
    }

    private void ShootWeapon(int bullets)
    {
        if (bullets.Equals(-1))
        {
            numBullets.text = "\u221e";
        }
        else
        {
            numBullets.text = "x " + bullets.ToString();
        }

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
        bullets--;

    }

    private void ShootWeaponSecondary(int bullets)
    {
        bulletsSecondaryC = -bullets;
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

    private void ShowMessage(string title, string msg, Sprite img)
    {
        Vector3 pos = contentMessage.GetComponent<RectTransform>().localPosition;
        contentMessage.GetComponent<RectTransform>().localPosition = new Vector3(pos.x, 0);

        messageImg.sprite = img;
        titleText.text = title;
        messageText.text = msg;
        showMessage = !showMessage;
        animHud.SetBool("Message", showMessage);
    }

    private void HideMessage()
    {
        showMessage = false;
        animHud.SetBool("Message", showMessage);
    }

    private void CoinCollected(int coins)
    {
        numCoins.text = "x " + coins.ToString();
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

    public void StartGame()
    {
        StartCoroutine(StartGameEnu());
    }

    private IEnumerator StartGameEnu()
    {
        //Unload Scenes if open
        if (SceneManager.loadedSceneCount > 1)
        {
            AsyncOperation op = SceneManager.UnloadSceneAsync(1, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
            while (!op.isDone)
            {
                yield return null;
            }
        }

        //LoadScene
        ShowScreenByName("LoadingScreen");
        AsyncOperation operation= SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);
        yield return new WaitUntil(() => operation.isDone);
        gameManager.SetPlayerValues();
        yield return new WaitForSeconds(waitingTimeLoad);
        ShowScreenByName("LoadingScreen");
        gameManager.SetPlayerValues();
        ResetAllValues();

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

    private void ResetAllValues()
    {
        //Update all necessary fields
        health.value = 1;
    }


    private void OnDisable()
    {
        inputManager.OnShowUI -= ShowUI;
        inputManager.OnShowInventory -= ShowInventory;
        inputManager.OnCancel -= HideMessage;
        gameManager.OnPlayerHit -= PlayerHit;
        gameManager.OnShootWeapon -= ShootWeapon;
        gameManager.OnCoinCollected -= CoinCollected;
        gameManager.OnShowMessage -= ShowMessage;
        gameManager.OnShowFeedback -= ShowFeedback;
    }

}
