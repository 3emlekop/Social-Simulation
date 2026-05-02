using TMPro;
using UnityEngine;
using Constants;

public class LogConsole : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI log;

    public static LogConsole Instance { get; private set; }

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
        AddSystemLine("History has been initialized");
    }

    public void AddSystemLine(string line)
    {
        AddLine($"<color={ConsoleColors.SystemMsg}>{line}</color>");
    }

    public void AddCharacterLine(string characterName, string line)
    {
        AddLine($"<color={ConsoleColors.CharacterName}>{characterName}:</color> {line}");
    }

    public static void AddLine(string line)
    {
        Instance.log.text += line + "\n\n";
    }
}
