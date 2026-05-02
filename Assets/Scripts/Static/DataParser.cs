using UnityEngine;
using Space.Data;
using Newtonsoft.Json;
using System.Collections.Generic;
using Space.Constants;

public class DataParser
{
    public static SocialsData Socials => JsonConvert.DeserializeObject<SocialsData>(Resources.Load<TextAsset>("Data/Socials").text);

    public static CommandTextData GetCommandTextData(string name)
    {
        return JsonConvert.DeserializeObject<CommandTextData>(Resources.Load<TextAsset>("Data/Commands/" + name)?.text) ?? new();
    }

    public static TextData GetStaticTextData(string name)
    {
        return JsonConvert.DeserializeObject<TextData>(Resources.Load<TextAsset>("Data/StaticTexts/" + name)?.text) ?? new();
    }
    
    public static Dictionary<string, string> GetCommandSignatures(string language)
    {
        return JsonConvert.DeserializeObject<Dictionary<string, string>>(Resources.Load<TextAsset>("Data/CommandSignatures/" + language)?.text) ?? new();
    }

    public static string ReplaceColorCodes(string text)
    {
        if (text.Contains('<'))
        {
            return text
            .Replace("</>", DialogColors.CloseTag)
            .Replace("<Key>", DialogColors.Key)
            .Replace("<Command>", DialogColors.Command)
            .Replace("<Error>", DialogColors.Error)
            .Replace("<Secret>", DialogColors.Secret)
            .Replace("<Task>", DialogColors.Task)
            .Replace("<Inactive>", DialogColors.Inactive)
            .Replace("<Tutorial>", DialogColors.Tutorial);
        }
        else
        {
            return text;
        }
    }
}
