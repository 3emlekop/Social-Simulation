namespace Space.Data
{
    using System;
    using Newtonsoft.Json;
    using UnityEngine;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class TranslationData
    {
        [SerializeField, JsonProperty("Language")] private string language;
        [SerializeField, JsonProperty("Data")] private string data;

        public string Language => language;
        public string Data => data;

        public TranslationData(string language)
        {
            this.language = language;
            data = "?";
        }
    }
}