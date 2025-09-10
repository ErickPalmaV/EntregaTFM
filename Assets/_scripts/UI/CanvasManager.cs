using _scripts.Core;
using _scripts.Weapons;
using System;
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
        private Slider health, dashCoolDown;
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
        private float timeBetweenLetters=0.1f;
        private bool isWriting = false;

        [SerializeField]
        private TMP_Text numCoins;

        [SerializeField]
        private UIFeedbackItem FeedbackPrefab;


        [SerializeField]
        private InputManager inputManager;
        [SerializeField]
        private SO_GameManager gameManager;
        private bool isPaused = false, isShowingUI = false, isInventory = false;

        private bool showMessage = false;
        [SerializeField]
        private float waitingTimeLoad = 3f;
        [SerializeField]
        private string uiNameScene = "UI";
        bool isOnlyUI = true;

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
            gameManager.OnShootWeaponSecondary += ShootWeaponSecondary;
            gameManager.OnChangeWeaponSecondary += ChangeSecondaryWeapon;
            gameManager.OnSetSecondaryWeapons += SetSecondaryWeapons;
            gameManager.OnDash += PlayerDash;
            gameManager.OnContinue += ContinueDialogue;

            SceneManager.sceneLoaded += OnLoadScene;

        }

        private void OnLoadScene(Scene arg0, LoadSceneMode arg1)
        {
            

        }

        private void ContinueDialogue(string msg, Sprite img = null)
        {
            StopAllCoroutines();
            if (img != null)
            {
                messageImg.sprite = img;
            }
            StartCoroutine(WritePhrase(msg));
        }

        private void PlayerDash(float coolDown)
        {
            dashCoolDown.value = 1f - (coolDown*0.33333f);
        }

        private void PlayerDead()
        {
            ShowScreenByName("GameOver");
            //SceneManager.UnloadSceneAsync(1, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
            PauseGame(true);
            ResetAllValues();
        }



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            animHud = hud.GetComponent<Animator>();

            //if (SceneManager.GetActiveScene().buildIndex == 0 && SceneManager.GetActiveScene().name == uiNameScene)
            //if (SceneManager.GetActiveScene().name == uiNameScene)
            //    ShowScreenByName("MainScreen");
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
            try
            {
                imgWeapon.sprite = weapon.WeaponData.weaponIcon;
                animHud.SetTrigger("WeaponHolder");
            }
            catch (Exception ex)
            {
                Debug.Log(ex.Message);
            }
        }

        public void SetSecondaryWeapons(List<GameObject> explosives)
        {
            for (int i = 0; i < turretSecondaryWeapons.Count; i++)
            {
                if (i < explosives.Count)
                {
                    turretSecondaryWeapons[i].SetActive(true);
                    turretSecondaryWeapons[i].GetComponent<Image>().color = explosives[i].GetComponent<Explosive>().SoExplosiveData.explosiveColor;
                }
                else
                {
                    turretSecondaryWeapons[i].SetActive(false);
                }
            }
        }

        private void ChangeSecondaryWeapon(Explosive explosive)
        {
            /*
            for (int i = 0; i < turretSecondaryWeapons.Count; i++)
            {
                turretSecondaryWeapons[i].GetComponent<Image>().sprite = imgSecondaryWeapons[index];
            }
            */
            for (int i = 0; i < turretSecondaryWeapons.Count; i++)
            {
                Image img = turretSecondaryWeapons[i].GetComponent<Image>();
                img.sprite = explosive.SoExplosiveData.explosiveIcon;
                img.color= explosive.SoExplosiveData.explosiveColor;
            }
        }

        private void ShootWeapon(int bullets)
        {
            if (gameManager.player.Weapon != null)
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
        }

        private void ShootWeaponSecondary(int explosives)
        {
            turretSecondaryWeapons[explosives].SetActive(false);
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
            //if (!isWriting)
            //{
                Vector3 pos = contentMessage.GetComponent<RectTransform>().localPosition;
                contentMessage.GetComponent<RectTransform>().localPosition = new Vector3(pos.x, 0);

                messageImg.sprite = img;
                titleText.text = title;
                messageText.text = "";
                StopAllCoroutines();
                StartCoroutine(WritePhrase(msg));
                showMessage = !showMessage;
                animHud.SetBool("Message", showMessage);
                PauseGame();
                SoundManager.Instance.PlayShowMessage();
            //}
        }

        private IEnumerator WritePhrase(String phrase)
        {
            isWriting = true;
            messageText.text = "";
            char[] letters = phrase.ToCharArray();
            foreach (char character in letters)
            {
                messageText.text += character;
                yield return new WaitForSecondsRealtime(timeBetweenLetters);
            }

            isWriting = false;
        }


        private void HideMessage()
        {
            if (showMessage)
            {
                StopAllCoroutines();
                messageText.text = "";
                showMessage = false;
                animHud.SetBool("Message", showMessage);
                PauseGame(false);
            }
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
            SoundManager.Instance.PlayShowMessage();
            gameManager.InventorySystem.OnInit();
        }


        public void ChangeBrightness(float value)
        {
            //brightness
        }

        public void ShowScreenByName(string name)
        {
            Debug.LogWarning("ShowScreenByName: " + name);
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

        public IEnumerator StartGameEnu()
        {
            if (gameManager.player) gameManager.player.gameObject.SetActive(false);
            gameManager.ClearAllGameObjects();
            List<Scene> scenes = gameManager.GetActiveScenes();
            Scene currentScene = SceneManager.GetActiveScene();

            //Starting from UI Scene
            if (currentScene.name.Equals(uiNameScene))
            {
                isOnlyUI = true;
            }
            else
            {
                isOnlyUI = false;
            }

            if (isOnlyUI)
            {
                ShowScreenByName("LoadingScreen");
                //Unload Scenes
                for (int i = 0; i < scenes.Count; i++)
                {
                    if (!scenes[i].name.Equals(uiNameScene))
                    {
                        AsyncOperation operation = SceneManager.UnloadSceneAsync(scenes[i]);
                        yield return new WaitUntil(() => operation.isDone);
                        Resources.UnloadUnusedAssets();
                    }
                }
                //Load Scenes
                for (int i = 0; i < gameManager.scenesToLoad.Count; i++)
                {
                    if (!(gameManager.scenesToLoad[i].Equals("UI") || scenes.Find(x => x.name.Equals("UI")) == null))
                    {
                        AsyncOperation operation = SceneManager.LoadSceneAsync(gameManager.scenesToLoad[i], LoadSceneMode.Additive);
                        yield return new WaitUntil(() => operation.isDone);
                    }
                }

                //LoadScenes indicated in SO GameManager "scenesToLoad"
                PauseGame(false);
                gameManager.SetPlayerValues();
                yield return new WaitForSecondsRealtime(waitingTimeLoad);
                ShowScreenByName("LoadingScreen");
                ResetAllValues();
                Debug.Log("Game Started!");

                //Unload UI
                for (int i = 0; i < scenes.Count; i++)
                {
                    if (scenes[i].name.Equals("UI"))
                    {
                        AsyncOperation op = SceneManager.UnloadSceneAsync(scenes[i]);
                        while (!op.isDone)
                        {
                            yield return null;
                        }
                        Resources.UnloadUnusedAssets();
                    }
                }
            }
            else
            {
                //Unload Scenes
                ShowScreenByName("LoadingScreen");
                for (int i = 0; i < scenes.Count; i++)
                {
                    if (!scenes[i].name.Equals("Main"))
                    {
                        AsyncOperation operationA = SceneManager.UnloadSceneAsync(scenes[i]);
                        yield return new WaitUntil(() => operationA.isDone);
                        Resources.UnloadUnusedAssets();
                    }

                }
                gameManager.ClearAllGameObjects();
                //Load Scenes
                for (int i = 0; i < gameManager.scenesToLoad.Count; i++)
                {
                        AsyncOperation operation = SceneManager.LoadSceneAsync(gameManager.scenesToLoad[i], LoadSceneMode.Additive);
                        yield return new WaitUntil(() => operation.isDone);
                }
                
                //LoadScenes indicated in SO GameManager "scenesToLoad"
                PauseGame(false);
                gameManager.SetPlayerValues();
                yield return new WaitForSecondsRealtime(waitingTimeLoad);
                
                ResetAllValues();
                Debug.Log("Game Started!");

                scenes = gameManager.GetActiveScenes();

                //Unload Main2
                for (int i = 0; i < scenes.Count; i++)
                {
                    if (scenes[i].name.Equals("Main"))
                    {
                        AsyncOperation op = SceneManager.UnloadSceneAsync(scenes[i]);
                        while (!op.isDone)
                        {
                            yield return null;
                        }
                        Resources.UnloadUnusedAssets();
                    }
                }
                gameManager.ClearAllGameObjects();
                ShowScreenByName("LoadingScreen");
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

        private void PauseGame()
        {
            isPaused = !isPaused;
            //isShowingUI = isPaused;

            if (isPaused)
            {
                Time.timeScale = 0;
                animHud.updateMode = AnimatorUpdateMode.UnscaledTime;
                gameManager.PlayerCanShoot(false);
            }
            else
            {
                Time.timeScale = 1;
                animHud.updateMode = AnimatorUpdateMode.Normal;
                gameManager.PlayerCanShoot(true);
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

        public void MainMenuButton()
        {
            StartCoroutine(MainMenuButtonEnu());
        }

        private IEnumerator MainMenuButtonEnu()
        {
            List<Scene> scenes = gameManager.GetActiveScenes();
            //Unload Scenes
            ShowScreenByName("LoadingScreen");
            for (int i = 0; i < scenes.Count; i++)
            {
                if (!scenes[i].name.Equals("Main"))
                {
                    AsyncOperation operation = SceneManager.UnloadSceneAsync(scenes[i]);
                    yield return new WaitUntil(() => operation.isDone);
                    Resources.UnloadUnusedAssets();
                }
            }

            //Load UI
            AsyncOperation operation1 = SceneManager.LoadSceneAsync("UI", LoadSceneMode.Additive);
            yield return new WaitUntil(() => operation1.isDone);
            Debug.Log("UI Loaded!");

            scenes = gameManager.GetActiveScenes();

            //Unload Main2
            for (int i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].name.Equals("Main"))
                {
                    AsyncOperation op = SceneManager.UnloadSceneAsync(scenes[i]);
                    while (!op.isDone)
                    {
                        yield return null;
                    }
                    Resources.UnloadUnusedAssets();
                }
            }
            ShowScreenByName("LoadingScreen");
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
            gameManager.OnPlayerDead -= PlayerDead;
            gameManager.OnShowFeedback -= ShowFeedback;
            gameManager.OnPauseGame -= PauseGame;
            gameManager.OnChangeWeapon -= ChangeWeapon;
            gameManager.OnShootWeaponSecondary -= ShootWeaponSecondary;
            gameManager.OnChangeWeaponSecondary -= ChangeSecondaryWeapon;
            gameManager.OnSetSecondaryWeapons -= SetSecondaryWeapons;
            gameManager.OnDash -= PlayerDash;
            gameManager.OnContinue -= ContinueDialogue;

            SceneManager.sceneLoaded -= OnLoadScene;
        }

    }
}