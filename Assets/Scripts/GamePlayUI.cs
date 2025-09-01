using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GamePlayUI : MonoBehaviour
{
    public static GamePlayUI instance;
    [SerializeField] CarController carController;
    [SerializeField] CarSounds carSounds;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gamePlayPanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject gameOverFadeInPanel;
    [SerializeField] GameObject countDown;
    [SerializeField] GameObject steeringWheel;
    [SerializeField] GameObject brake;
    [SerializeField] GameObject accelerator;
    [SerializeField] TextMeshProUGUI carSpeed;
    [SerializeField] TextMeshProUGUI coinsCount;
    [SerializeField] TextMeshProUGUI playerCoins;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip btnSound;
    [SerializeField] AudioClip coinSound;
    [SerializeField] AudioClip carCrashSound;
    internal int coinCount;
    internal bool hasGameEnd;
    internal int hasSpeed;
    internal bool hasCarSound;


    void Awake()
    {
            instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        coinCount = 0;
        hasGameEnd = false;
        hasCarSound = false;
        gamePlayPanel.SetActive(true);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        StartCoroutine(StartDelay());
    }

    // Update is called once per frame
    void Update()
    {
        if(carController.hasGameOver == false){
            float speed = carController.carRigidbody.linearVelocity.magnitude * 8f;
            if(speed < 120f){
                carSpeed.text = speed.ToString("0") + " m/h";
            }
            else{
                carSpeed.text = "120 m/h";
            }
        }
    }

    public void gamePlayBtn(string Select){
        if(Select == "Pause"){
            pausePanel.SetActive(true);
            SoundSettingBtn();
            Time.timeScale = 0;
            hasCarSound = true;
            carSounds.PauseSound();
        }
        else if(Select == "Resume"){
            pausePanel.SetActive(false);
            SoundSettingBtn();
            Time.timeScale = 1;
            hasCarSound = false;
            carSounds.PauseSound();
        }
        else if(Select == "MainMenu"){
            SceneManager.LoadScene(0);
            SoundSettingBtn();
            Time.timeScale = 1;
        }
        else if(Select == "RePlay"){
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            SoundSettingBtn();
        }
        else if(Select == "GameOver"){
        gameOverPanel.SetActive(true);
        playerCoins.text = coinCount.ToString();
        SaveCoin();
        hasGameEnd = true;
        }
        else if(Select == "Exit"){
            Application.Quit();
            SoundSettingBtn();
        }
        else{
            Debug.Log("Button Error");
        }
    }

    internal void GetCoin(){
        coinCount = coinCount + 1;
        coinsCount.text = coinCount.ToString();
        if(PlayerPrefs.GetInt("Sounds", 0) == 1){
            audioSource.PlayOneShot(coinSound);
        }
    }

    void SaveCoin(){
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + coinCount);
    }

    internal void CarCrashSound(){
        if(PlayerPrefs.GetInt("Sounds", 0) == 1){
            audioSource.PlayOneShot(carCrashSound);
        }
    }
    internal void GameOverFadeIn(){
        gameOverFadeInPanel.GetComponent<Animator>().SetTrigger("Fade-in");
    }

    IEnumerator StartDelay(){
        steeringWheel.SetActive(false);
        brake.SetActive(false);
        accelerator.SetActive(false);
        countDown.SetActive(true);
        float pauseTime = Time.realtimeSinceStartup + 3.5f;
        while(Time.realtimeSinceStartup < pauseTime)
        yield return 0;
        countDown.SetActive(false);
        steeringWheel.SetActive(true);
        brake.SetActive(true);
        accelerator.SetActive(true);
    }

    void SoundSettingBtn(){
        if(PlayerPrefs.GetInt("Sounds", 0) == 1){
            audioSource.PlayOneShot(btnSound);
        }
    }
}
