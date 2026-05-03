namespace Data
{
    using System;
    using System.Linq;
    using Newtonsoft.Json;
    using Constants;
    using UnityEngine;
    using Enums;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class TextData
    {
        [SerializeField, JsonProperty("Translations")] private TranslationData[] translations;

        public string DefaultData => translations.FirstOrDefault()?.Data ?? Defaults.NoData;
        public string TranslatedData
        {
            get
            {
                foreach (var translation in translations)
                {
                    if (translation.Language.ToLower() == SceneLoader.Instance.GlobalData.language.ToLower())
                    {
                        return DataConverter.ReplaceColorCodes(translation.Data);
                    }
                }
                return DefaultData;
            }
        }

        public TextData(string language)
        {
            translations = new TranslationData[] { new(language) };
        }
    }
}