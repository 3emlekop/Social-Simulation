using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterCreator : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_InputField surnameInput;
    [SerializeField] private TMP_InputField ageInput;
    [SerializeField] private Button[] mentalityButtons;
    [SerializeField] private TMP_InputField moneyInput;
    [Header("Data")]
    [SerializeField] private string[] engNames;
    [SerializeField] private string[] engSurnames;
    [SerializeField] private string[] ukrNames;
    [SerializeField] private string[] ukrSurnames;

    private int selectedSprite = 0;
    private int selectedMentality = 0;

    public void Reset()
    {
        
    }

    public void Randomize()
    {
        ageInput.text = Random.Range(18, 100).ToString();
    }

    public void SelectMentality(int id)
    {
        foreach(var button in mentalityButtons)
        {
            button.interactable = true;
        }
        if(mentalityButtons.Length > 0)
        {
            mentalityButtons[id % mentalityButtons.Length].interactable = false;
        }

    }

    public void SelectGender(int id)
    {
        
    }

    public void NextSprite()
    {
        
    }

    public void PrevSprite()
    {
        
    }

    public void Create()
    {
        if(string.IsNullOrEmpty(nameInput.text))
        {
            MessagePopUp.Instance.Show("Name cannot be empty");
            return;
        }

        if(string.IsNullOrEmpty(surnameInput.text))
        {
            MessagePopUp.Instance.Show("Surname cannot be empty");
            return;
        }

        if(string.IsNullOrEmpty(ageInput.text))
        {
            MessagePopUp.Instance.Show("Age cannot be empty");
            return;
        }

        if(string.IsNullOrEmpty(moneyInput.text))
        {
            MessagePopUp.Instance.Show("Money cannot be empty");
            return;
        }
    }
}
