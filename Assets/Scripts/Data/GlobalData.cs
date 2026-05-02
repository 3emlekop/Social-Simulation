namespace Data
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using UnityEngine;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class GlobalData
    {
        [SerializeField, JsonProperty("CharactersData")] public List<CharacterData> charactersData;
        [SerializeField, JsonProperty("CurrentMap")] public byte currentMap;
        [SerializeField, JsonProperty("Language")] public string language;
    }
}