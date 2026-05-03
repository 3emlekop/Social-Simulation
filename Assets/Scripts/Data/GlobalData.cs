namespace Data
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using UnityEngine;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class GlobalData
    {
        [SerializeField, JsonProperty("CharactersData")] public List<CharacterData> charactersData = new();
        [SerializeField, JsonProperty("CurrentMap")] public byte currentMap = byte.MaxValue;
        [SerializeField, JsonProperty("CreationCharacters")] public int creationCharacters = 0;
        [SerializeField, JsonProperty("Started")] public bool started = false;

        [SerializeField, JsonProperty("Language")] public string language = "ENG";
        [SerializeField, JsonProperty("Volume")] public float volume = 0.5f;
        [SerializeField, JsonProperty("Autosaving")] public bool autosaving = true;
        [SerializeField, JsonProperty("DarkMode")] public bool darkMode = true;

        public void ClearSimulationData()
        {
            charactersData.Clear();
            currentMap = byte.MaxValue;
            creationCharacters = 0;
            started = false;
        }
    }
}