using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Space.Data;
using Space.Constants;
using System;
using Space.Enums;

public class SceneLoader : MonoBehaviour
{

    public static SceneLoader Instance { get; private set; }
    public GlobalData GlobalData { get; private set; }
    public bool initializationStage = true;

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
    }

    public void LoadGame(string saveName)
    {
        initializationStage = true;
        SaveData = SaveParser.ReadSaveFile(saveName);
        if (SaveData == null)
        {
            MessagePopUp.Instance.Show("Couldn't load selected save file");
            return;
        }

        if (SaveData.gameVersion != MainMenuManager.Instance.GameVersion)
        {
            if (Mathf.Abs(SaveData.gameVersion - MainMenuManager.Instance.GameVersion) > 10)
            {
                MessagePopUp.Instance.Show("Couldn't load selected save file");
                return;
            }
            ConfirmationPopUp.Instance.Show($"Save file game version {DialogColors.Task}({(SaveData.gameVersion == default ? "Unknown" : ValueConverter.ToVersion(SaveData.gameVersion))}){DialogColors.CloseTag} is older than the current one {DialogColors.Task}({ValueConverter.ToVersion(MainMenuManager.Instance.GameVersion)}){DialogColors.CloseTag}. This may cause an incorrect behavior. Are you sure you want to continue?", Load);
        }
        else
        {
            Load();
        }

        void Load()
        {
            GlobalData.LoadGameData(SaveData.PlayerData?.nickname);
            if(GlobalData.CurrentGameData == null)
            {
                GlobalData.CreateGameData(Defaults.Nickname, (Difficulty)SaveData.initialDifficulty);
            }
            SaveParser.OnGlobalDataSaved.RemoveAllListeners();

            Resources.UnloadUnusedAssets();
            LoadingScreen.Instance.FadingAnimator.FadeIn(() =>
            {
                StartCoroutine(LoadSceneAsync(1));
            });
        }
    }

    private IEnumerator LoadSceneAsync(int id)
    {
        Time.timeScale = 0;
        LoadingScreen.Instance.SliderValue = 0f;
        MusicManager.Instance.StopMusic();

        AsyncOperation operation = SceneManager.LoadSceneAsync(id);

        while (operation.isDone == false)
        {
            LoadingScreen.Instance.SliderValue = operation.progress * 1.1f;
            yield return null;
        }
        if (id == 0)
        {
            SaveData = null;
        }
        Time.timeScale = 1;
    }

    public void LoadScene(int id)
    {
        SaveParser.WriteGlobalData(GlobalData);
        MusicManager.Instance.StopMusic();

        LoadingScreen.Instance.FadingAnimator.FadeIn(() =>
        {
            StartCoroutine(LoadSceneAsync(id));
        });
    }
}
