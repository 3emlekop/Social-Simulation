using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button loadButton;

    private void Start()
    {
        loadButton.interactable = SceneLoader.Instance.GlobalData.currentMap != byte.MaxValue;
    }

    public void Load()
    {
        SceneLoader.Instance.LoadScene(1);
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void LoadMainMenu()
    {
        SaveParser.WriteGlobalData(SceneLoader.Instance.GlobalData);
        SceneLoader.Instance.LoadScene(0);
    }
}
