using TMPro;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public static MainMenu instance;
    [SerializeField] LoadingPanel loadingPanel;
    [SerializeField] GameObject optionPanel;
    [SerializeField] GameObject onBtn;
    [SerializeField] GameObject offBtn;
    [SerializeField] TextMeshProUGUI totalCoins;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource backgroundAudio;
    [SerializeField] AudioClip btnSound;

    void Awake()
    {
            instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        if(PlayerPrefs.GetInt("Sounds", 0) == 1){
            backgroundAudio.Play();
        }else{
            backgroundAudio.Stop();
        }
        
        backgroundAudio.Play();
        AddCoins();
        optionPanel.SetActive(false);
        OffBtn();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void MainMenuBtn(string Select)
    {
        if(Select == "Play")
        {
            loadingPanel.LoadScene();
            SoundSettingBtn();
        }
        else if(Select == "Option"){
            optionPanel.SetActive(true);
            SoundSettingBtn();
        }
        else if(Select == "Cut"){
            optionPanel.SetActive(false);
            SoundSettingBtn();
        }
        else{
            Debug.Log("ButtonError");
        }
    }

    void AddCoins(){
        totalCoins.text = PlayerPrefs.GetInt("Coins").ToString();
    }
    internal void BackgroundAudio(){
        backgroundAudio.Stop();
    }

    public void OnBtn(){
        onBtn.SetActive(false);
        offBtn.SetActive(true);
        PlayerPrefs.SetInt("Sounds", 0);
        SoundSetting();
    }

    public void OffBtn(){
        onBtn.SetActive(true);
        offBtn.SetActive(false);
        PlayerPrefs.SetInt("Sounds", 1);
        SoundSetting();
    }

    void SoundSetting(){
        if(PlayerPrefs.GetInt("Sounds", 0) == 1){
            backgroundAudio.Play();
        }else{
            backgroundAudio.Stop();
        }
    }
    void SoundSettingBtn(){
        if(PlayerPrefs.GetInt("Sounds", 0) == 1){
            audioSource.PlayOneShot(btnSound);
        }
    }
}
