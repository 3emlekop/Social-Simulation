using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Data;

public class SceneLoader : MonoBehaviour
{

    public static SceneLoader Instance { get; private set; }
    public GlobalData GlobalData { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        GlobalData = SaveParser.ReadGlobalData();

        if(GlobalData == null)
        {
            GlobalData = new();
            SaveParser.WriteGlobalData(GlobalData);
        }
    }

    private IEnumerator LoadSceneAsync(int id)
    {
        Time.timeScale = 0;
        LoadingScreen.Instance.SliderValue = 0f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(id);

        while (operation.isDone == false)
        {
            LoadingScreen.Instance.SliderValue = operation.progress * 1.1f;
            yield return null;
        }
        Time.timeScale = 1;
    }

    public void LoadScene(int id)
    {
        SaveParser.WriteGlobalData(GlobalData);
        SaveParser.OnGlobalDataSaved.RemoveAllListeners();

        Resources.UnloadUnusedAssets();
        LoadingScreen.Instance.FadingAnimator.FadeIn(() =>
        {
            StartCoroutine(LoadSceneAsync(id));
        });
    }
}
