using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using Space.Data;
using System.Collections.Generic;
using UnityEngine.Events;
using Space.Constants;
using System.Linq;

public class SaveParser
{
    public static readonly string SaveFilesPath = Path.Combine(Application.persistentDataPath, "SaveFiles");
    public static readonly string GlobalDataPath = Path.Combine(Application.persistentDataPath, "GlobalData.json");
    
    public static List<SavePreviewData> CachedPreviews { get; private set; } = new();
    
    private static readonly JsonSerializerSettings JSONSettings = new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.Auto
    };
    public static UnityEvent OnGlobalDataSaved { get; private set; } = new();
    public static UnityEvent OnFileSave { get; private set; } = new();

    private static void CheckDirectory()
    {
        if (!Directory.Exists(SaveFilesPath))
        {
            Directory.CreateDirectory(SaveFilesPath);
        }
    }

    public static void SyncSavePreviews()
    {
        CheckDirectory();
        
        string[] currentFiles = Directory.GetFiles(SaveFilesPath, "*.json");
        HashSet<string> currentFileNames = new HashSet<string>(currentFiles.Select(Path.GetFileNameWithoutExtension));

        CachedPreviews.RemoveAll(preview => !currentFileNames.Contains(preview.FileName));

        HashSet<string> cachedFileNames = new HashSet<string>(CachedPreviews.Select(p => p.FileName));
        
        foreach (string filePath in currentFiles)
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            
            if (!cachedFileNames.Contains(fileName))
            {
                SaveData data = ReadSaveFile(fileName);
                if (data != null)
                {
                    CachedPreviews.Add(new SavePreviewData
                    {
                        FileName = data.fileName,
                        Version = data.gameVersion == default ? "Unknown" : ValueConverter.ToVersion(data.gameVersion),
                        PlayerName = data.PlayerData?.nickname ?? Defaults.Nickname,
                        PlayTime = data.worldTime,
                        CreationTime = GetSaveLastWriteTime(data.fileName)
                    });
                }
            }
        }

        CachedPreviews.Sort((a, b) => b.CreationTime.CompareTo(a.CreationTime));
    }

    public static void WriteGlobalData(GlobalData data)
    {
        try
        {
            File.WriteAllText(GlobalDataPath, JsonConvert.SerializeObject(data, Formatting.Indented, JSONSettings));
            OnGlobalDataSaved.Invoke();
        }
        catch (Exception exception)
        {
            Debug.LogError($"Error saving global data: {exception}");
        }
    }

    public static GlobalData ReadGlobalData()
    {
        if (File.Exists(GlobalDataPath) == false)
        {
            GlobalData newGlobalData = new();
            WriteGlobalData(newGlobalData);
            return newGlobalData;
        }

        try
        {
            return JsonConvert.DeserializeObject<GlobalData>(File.ReadAllText(GlobalDataPath), JSONSettings);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Unable to load global data: {exception}");
            ConfirmationPopUp.Instance.Show($"{DialogColors.Key}[WARNING]{DialogColors.CloseTag} Global saved data file could not be loaded.");
            GlobalData newGlobalData = new();
            WriteGlobalData(newGlobalData);
            return newGlobalData;
        }
    }

    public static void WriteSaveFile(SaveData save)
    {
        CheckDirectory();
        try
        {
            OnFileSave.Invoke();
            File.WriteAllText(Path.Combine(SaveFilesPath, $"{save.fileName}.json"), JsonConvert.SerializeObject(save, Formatting.Indented, JSONSettings));
            
            SyncSavePreviews(); 
        }
        catch (Exception exception)
        {
            Debug.LogError($"File saving error: {exception}");
        }
    }

    public static SaveData ReadSaveFile(string fileName)
    {
        CheckDirectory();
        string filePath = Path.Combine(SaveFilesPath, $"{fileName}.json");

        if (File.Exists(filePath) == false)
        {
            Debug.LogError($"Save file {fileName} not found at {filePath}");
            return SceneLoader.Instance.SaveData;
        }

        try
        {
            return JsonConvert.DeserializeObject<SaveData>(File.ReadAllText(filePath), JSONSettings);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Unable to load save file \'{fileName}\': {exception.Message}");
            return null;
        }
    }

    public static DateTime GetSaveLastWriteTime(string fileName)
    {
        return File.GetLastWriteTime(Path.Combine(SaveFilesPath, fileName) + ".json");
    }

    public static void DeleteSaveFile(string fileName)
    {
        CheckDirectory();
        string filePath = Path.Combine(SaveFilesPath, $"{fileName}.json");
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            SyncSavePreviews();
        }
    }

    public static bool SaveFileExists(string fileName)
    {
        return File.Exists(Path.Combine(SaveFilesPath, $"{fileName}.json"));
    }

    public static void ClearSaveFiles()
    {
        CheckDirectory();

        try
        {
            string[] files = Directory.GetFiles(SaveFilesPath, "*.json");
            foreach (string file in files)
            {
                File.Delete(file);
            }
            File.Delete(GlobalDataPath);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Error clearing save files: {exception}");
        }
    }

    public static TextData GetTextData()
    {
        return JsonConvert.DeserializeObject<TextData>(Resources.Load<TextAsset>("Data/TextData").text);
    }
}
