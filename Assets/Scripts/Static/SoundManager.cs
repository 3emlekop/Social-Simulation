using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private string[] soundNames;

    private Dictionary<string, AudioClip> soundsDictionary;

    public static SoundManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        soundsDictionary = new Dictionary<string, AudioClip>();
        for (int i = 0; i < soundNames.Length && i < sounds.Length; i++)
        {
            soundsDictionary.Add(soundNames[i], sounds[i]);
        }
    }

    public void PlaySound(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return;
        }

        if (soundsDictionary.TryGetValue(name, out var reference))
        {
            audioSource.clip = reference;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning($"[SoundManager] Event name '{name}' not found.");
        }
    }
}