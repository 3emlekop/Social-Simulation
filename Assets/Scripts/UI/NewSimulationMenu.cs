using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewSimulationMenu : MonoBehaviour
{
    [SerializeField] private Button[] mapButtons;
    [SerializeField] private TMP_InputField characterCountInput;

    public byte SelectedMap { get; private set; }
    public int CharactersCount
    {
        get
        {
            if (int.TryParse(characterCountInput.text, out int count))
            {
                return count;
            }
            return 0;
        }
        private set
        {
            characterCountInput.text = Mathf.Clamp(value, 0, 1000).ToString();
        }
    }

    private void Start()
    {
        SelectMap(0);
    }

    public void SelectMap(int id)
    {
        foreach (var button in mapButtons)
        {
            button.interactable = true;
        }
        if (mapButtons.Length > 0)
        {
            mapButtons[id % mapButtons.Length].interactable = false;
        }
    }

    public void Create()
    {
        if (SceneLoader.Instance.GlobalData.currentMap != byte.MaxValue)
        {
            ConfirmationPopUp.Instance.Show("Simulation already exists. Do you want to override it?", Confirm);
        }
        else
        {
            Confirm();
        }

        void Confirm()
        {
            SceneLoader.Instance.GlobalData.ClearSimulationData();
            SceneLoader.Instance.GlobalData.currentMap = SelectedMap;
            SceneLoader.Instance.GlobalData.creationCharacters = CharactersCount;
            
            SaveParser.WriteGlobalData(SceneLoader.Instance.GlobalData);
            SceneLoader.Instance.LoadScene(1);
        }
    }
}