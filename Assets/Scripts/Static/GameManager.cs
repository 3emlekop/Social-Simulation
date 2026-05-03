using System.Collections.Generic;
using Data;
using Entities;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    [Header("World")]
    [SerializeField] private Map[] maps;
    [SerializeField] private Transform charactersParent;
    [SerializeField] private Character characterPrefab;
    [Header("UI")]
    [SerializeField] private CharacterDetails characterDetails;
    [SerializeField] private TextMeshProUGUI timeScaleLabel;

    private List<Character> characters = new();

    public static GameManager Instance { get; private set; }
    public IReadOnlyCollection<Character> Characters => characters.AsReadOnly();
    public Map CurrentMap => maps[SceneLoader.Instance.GlobalData.currentMap];
    public CharacterDetails CharacterDetails => characterDetails;
    public UnityEvent OnTick { get; private set; } = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

        InitializeCharacters();
        Timer.Create(transform, OnTick.Invoke, 1, true);
    }

    private void InitializeCharacters()
    {
        foreach (var data in SceneLoader.Instance.GlobalData.charactersData)
        {
            CreateCharacter(data);
        }
    }

    public void CreateCharacter(CharacterData data)
    {
        Character newCharacter = Instantiate(characterPrefab, charactersParent);
        characters.Add(newCharacter);
        newCharacter.Init(data);
    }

    public void SlowerTime()
    {
        Time.timeScale = Mathf.Clamp(Time.timeScale - 1f, 0, 5);
        timeScaleLabel.text = Time.timeScale.ToString() + 'x';
    }

    public void FasterTime()
    {
        Time.timeScale = Mathf.Clamp(Time.timeScale + 1f, 0, 5);
        timeScaleLabel.text = Time.timeScale.ToString() + 'x';
    }
}
