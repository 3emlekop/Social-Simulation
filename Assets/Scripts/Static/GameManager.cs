using System;
using System.Collections.Generic;
using Entities;
using Mechanics;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Character[] mainCharacters;
    [SerializeField] private Transform npcsParent;
    [SerializeField] private Transform choresParent;
    [SerializeField] private CharacterDetails detailsMenu;
    [SerializeField] private TextMeshProUGUI timeScaleText;

    public static GameManager Instance { get; private set; }

    public IReadOnlyCollection<Character> Characters => characters.AsReadOnly(); 
    public IReadOnlyCollection<Chore> Chores => chores.AsReadOnly(); 
    public Character RandomCharacter => characters[UnityEngine.Random.Range(0, characters.Count)];

    private List<Character> characters = new();
    private List<Chore> chores = new();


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

        foreach(Transform child in npcsParent)
        {
            if(child.TryGetComponent(out Character character))
            {
                characters.Add(character);
            }
        }

        foreach(Transform child in choresParent)
        {
            if(child.TryGetComponent(out Chore character))
            {
                chores.Add(character);
            }
        }

        InitMainCharacters();
        Timer.Create(transform, UpdateCharacters, 1, true);
    }

    private void InitMainCharacters()
    {
        foreach (var character in mainCharacters)
        {
            character.Interface.OnClick.AddListener(() =>
            {
                detailsMenu.Open();
                detailsMenu.Apply(character.Data);
            });
        }
    }

    public void SlowerTime()
    {
        Time.timeScale = Mathf.Clamp(Time.timeScale - 1f, 0, 5);
        timeScaleText.text = Time.timeScale.ToString() + 'x';
    }

    public void FasterTime()
    {
        Time.timeScale = Mathf.Clamp(Time.timeScale + 1f, 0, 5);
        timeScaleText.text = Time.timeScale.ToString() + 'x';
    }

    private void UpdateCharacters()
    {
        foreach (var character in Characters)
        {
            character.DecreaseStats();
            character.UpdateInterfaces();
            character.UpdateTasks();
        }
    }
}
