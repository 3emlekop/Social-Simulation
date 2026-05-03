using Constants;
using Data;
using Enums;
using Newtonsoft.Json;
using UnityEngine;

public class ResourceLoader : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite[] boySprites;
    [SerializeField] private Sprite[] manSprites;
    [SerializeField] private Sprite[] girlSprites;
    [SerializeField] private Sprite[] womanSprites;
    [Header("Names / Surnames")]
    [SerializeField] private string[] manNames;
    [SerializeField] private string[] womanNames;
    [SerializeField] private string[] surnames;

    public static ResourceLoader Instance { get; private set; }
    public string RandomManName => manNames[Random.Range(0, manNames.Length)];
    public string RandomWomanName => womanNames[Random.Range(0, womanNames.Length)];
    public string RandomSurname => surnames[Random.Range(0, surnames.Length)];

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
    }

    public Sprite GetSprite(int age, Gender gender, int id)
    {
        if (age < 18)
        {
            switch (gender)
            {
                case Gender.Male: return boySprites[id];
                case Gender.Female: return girlSprites[id];
                default: return default;
            }
        }
        else
        {
            switch (gender)
            {
                case Gender.Male: return manSprites[id];
                case Gender.Female: return womanSprites[id];
                default: return default;
            }
        }
    }

    public string GetRandomName(Gender gender)
    {
        switch (gender)
        {
            case Gender.Male: return RandomManName;
            case Gender.Female: return RandomWomanName;
            default: return "ERROR";
        }
    }

    public static TextData GetTextData()
    {
        return JsonConvert.DeserializeObject<TextData>(Resources.Load<TextAsset>("Data/TextData").text);
    }

    public static TextData GetStaticTextData(string name)
    {
        return JsonConvert.DeserializeObject<TextData>(Resources.Load<TextAsset>("Data/StaticTexts/" + name)?.text) ?? new(Defaults.Language);
    }
}
