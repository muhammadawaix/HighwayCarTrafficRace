using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingPanel : MonoBehaviour
{
    [SerializeField] GameObject loadingPanel;
    [SerializeField] Slider slider;
    [SerializeField] TextMeshProUGUI loadingValue;
    public void LoadScene(){
        StartCoroutine(LoadAsyncScene());
        loadingPanel.SetActive(true);
        MainMenu.instance.BackgroundAudio();
    }
    IEnumerator LoadAsyncScene(){
            yield return new WaitForSeconds(3f);
        AsyncOperation operation = SceneManager.LoadSceneAsync(1);
        while(operation.isDone == false){
            float process = Mathf.Clamp01(operation.progress/0.9f);
            slider.value = process;
            loadingValue.text = (process*100).ToString() + "%";
            yield return null;
        }
    }
}
