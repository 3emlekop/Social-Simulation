using System;
using Enums;
using Newtonsoft.Json;
using UnityEngine;

namespace Data
{
    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class CharacterData
    {
        [SerializeField, JsonProperty("Name")] public string name;
        [SerializeField, JsonProperty("Surname")] public string surname;
        [SerializeField, JsonProperty("Gender")] public byte gender;
        [SerializeField, JsonProperty("Mentality")] public byte mentality;
        [SerializeField, JsonProperty("Age")] public byte age;
        [SerializeField, JsonProperty("SpriteID")] public int spriteID;
        [SerializeField, JsonProperty("Hunger")] public int hunger;
        [SerializeField, JsonProperty("Boredom")] public int boredom;
        [SerializeField, JsonProperty("Sociality")] public int sociality;
        [SerializeField, JsonProperty("Money")] public uint money;
        [SerializeField, JsonProperty("Position")] public GameObjectData position;
    }
}