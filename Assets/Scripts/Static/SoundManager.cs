using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using Space.Enums;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private EventReference[] reverbSnapshots;
    [SerializeField] private EventReference[] eventReferences;
    [SerializeField] private string[] eventNames;

    private Dictionary<string, EventReference> eventsDictionary;
    private List<EventInstance> snapshotInstances = new();

    public static SoundManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        foreach (var snapshot in reverbSnapshots)
        {
            snapshotInstances.Add(RuntimeManager.CreateInstance(snapshot));
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        eventsDictionary = new Dictionary<string, EventReference>();
        for (int i = 0; i < eventNames.Length && i < eventReferences.Length; i++)
        {
            eventsDictionary.Add(eventNames[i], eventReferences[i]);
        }
    }

    private void Start()
    {
        RuntimeManager.LoadBank("Master", true);
    }

    public void SetReverbType(ReverbType type)
    {
        int typeValue = (int)type;
        if (typeValue >= 0 && typeValue < snapshotInstances.Count)
        {
            snapshotInstances[typeValue].start();
        }
    }

    public void PlaySound(string name, Vector3 position)
    {
        if (string.IsNullOrEmpty(name))
        {
            return;
        }

        if (eventsDictionary.TryGetValue(name, out var reference))
        {
            RuntimeManager.PlayOneShot(reference, position);
        }
        else
        {
            Debug.LogWarning($"[SoundManager] Event name '{name}' not found.");
        }
    }

    public EventInstance CreateInstance(string name, Transform source)
    {
        if (eventsDictionary.TryGetValue(name, out var reference))
        {
            EventInstance instance = RuntimeManager.CreateInstance(reference);
            if (source != null)
            {
                instance.set3DAttributes(RuntimeUtils.To3DAttributes(source));
            }
            return instance;
        }


        Debug.LogWarning($"[SoundManager] Event name '{name}' not found.");
        return default;
    }
}