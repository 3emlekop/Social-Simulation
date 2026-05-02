namespace Space.Data
{
    using System;
    using System.Linq;
    using Newtonsoft.Json;
    using Constants;
    using UnityEngine;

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
                    if (translation.Language == SceneLoader.Instance.GlobalData.Settings.language)
                    {
                        return DataParser.ReplaceColorCodes(translation.Data);
                    }
                }
                return DefaultData;
            }
        }

        public TextData()
        {
            translations = new TranslationData[] { new(Languages.English) };
        }

        public TextData(string language)
        {
            translations = new TranslationData[] { new(language) };
        }
    }
}