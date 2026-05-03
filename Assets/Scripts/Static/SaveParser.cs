using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using Data;
using UnityEngine.Events;
using Constants;

public class SaveParser
{
    public static readonly string GlobalDataPath = Path.Combine(Application.persistentDataPath, "GlobalData.json");


    private static readonly JsonSerializerSettings JSONSettings = new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.Auto
    };
    public static UnityEvent OnGlobalDataSaved { get; private set; } = new();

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
            return null;
        }

        try
        {
            return JsonConvert.DeserializeObject<GlobalData>(File.ReadAllText(GlobalDataPath), JSONSettings);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Unable to load global data: {exception}");
            ConfirmationPopUp.Instance.Show($"{Colors.Action}[WARNING]{Colors.CloseTag} Global saved data file could not be loaded.");
            GlobalData newGlobalData = new();
            WriteGlobalData(newGlobalData);
            return newGlobalData;
        }
    }
}
