using _scripts.Core;
using _scripts.Weapons;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _scripts.UI
{
    public class CanvasManager : MonoBehaviour
    {

        [SerializeField]
        private Canvas canvas;
        [SerializeField]

        //Screens
        private List<GameObject> screens;
        private string lastScreen = "";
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
        private bool isPaused = false, isShowingUI = false, isInventory = false;

        //For testing
        private int weaponIndex = 0;
        [SerializeField]
        private int bulletsSecondaryC = 3;
        private bool showMessage = false;
        [SerializeField]
        private float waitingTimeLoad = 3f;
        [SerializeField]
        private string uiNameScene = "UI";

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
            gameManager.OnPauseGame += PauseGame;
            gameManager.OnChangeWeapon += ChangeWeapon;

        }



        private void PlayerDead()
        {
            ShowScreenByName("GameOver");
            SceneManager.UnloadSceneAsync(1, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
            ResetAllValues();
        }



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            animHud = hud.GetComponent<Animator>();

            if (SceneManager.GetActiveScene().buildIndex == 0 && SceneManager.GetActiveScene().name == uiNameScene)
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

        private void ChangeWeapon(Weapon weapon)
        {
            imgWeapon.sprite = weapon.WeaponData.weaponIcon;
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
            PauseGame();
        }

        private void HideMessage()
        {
            showMessage = false;
            animHud.SetBool("Message", showMessage);
            PauseGame(false);
        }

        private void CoinCollected(int coins)
        {
            numCoins.text = "x " + coins.ToString();
            animHud.SetTrigger("ScoreImage");
        }

        private void ShowUI()
        {
            if (!isInventory)
            {
                isShowingUI = !isShowingUI;
                PauseGame();
                ShowScreenByName("PauseScreen");
            }
        }

        public void ShowInventory()
        {
            if (!isShowingUI)
            {
                isInventory = !isInventory;
                ShowScreenByName("Inventory");
                PauseGame();
            }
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

            if (name.Contains("Pause"))
            {
                lastScreen = name;
            }
            else if (name.Contains("Main"))
            {
                lastScreen = "";
            }
        }

        public void StartGame()
        {
            StartCoroutine(StartGameEnu());
        }

        private IEnumerator StartGameEnu()
        {
            bool isOnlyUI = false;

            //Unload Scenes if open, Main always persists
            List<Scene> scenes = gameManager.GetActiveScenes();
            //if (scenes.Count > 1 && scenes.Find(x=>x.name.Equals(uiNameScene))==null) 
            //{
            for (int i = 0; i < scenes.Count; i++)
            {
                if (!scenes[i].name.Equals("Main"))
                {
                    AsyncOperation op = SceneManager.UnloadSceneAsync(scenes[i]);
                    while (!op.isDone)
                    {
                        yield return null;
                    }
                }
            }
            //}

            gameManager.ClearAllGameObjects();
            //LoadScenes indicated in SO GameManager "scenesToLoad"
            ShowScreenByName("LoadingScreen");

            for (int i = 0; i < gameManager.scenesToLoad.Length; i++)
            {
                if (!(gameManager.scenesToLoad[i].Equals("Main") || scenes.Find(x => x.name.Equals("Main")) == null))
                {
                    AsyncOperation operation = SceneManager.LoadSceneAsync(gameManager.scenesToLoad[i], LoadSceneMode.Additive);
                    yield return new WaitUntil(() => operation.isDone);
                }
            }

            PauseGame(false);
            gameManager.SetPlayerValues();
            yield return new WaitForSecondsRealtime(waitingTimeLoad);
            ShowScreenByName("LoadingScreen");
            gameManager.SetPlayerValues();
            ResetAllValues();
            Debug.Log("Game Started!");

        }

        public void QuitGame()
        {
            Application.Quit();
        }

        private void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void PauseGame()
        {
            isPaused = !isPaused;
            //isShowingUI = isPaused;

            if (isPaused)
            {
                Time.timeScale = 0;
                animHud.updateMode = AnimatorUpdateMode.UnscaledTime;
            }
            else
            {
                Time.timeScale = 1;
                animHud.updateMode = AnimatorUpdateMode.Normal;
            }
        }

        public void PauseGame(bool pause)
        {
            isPaused = !pause;
            PauseGame();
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

        public void BackOptions()
        {
            if (lastScreen.Contains("Pause"))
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
            CoinCollected(0);
            gameManager.ResetGame();
            isShowingUI = false;
            isInventory = false;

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
            gameManager.OnPauseGame -= PauseGame;
            gameManager.OnChangeWeapon -= ChangeWeapon;
        }

    }
}