namespace Space.Data
{
    using System;
    using Newtonsoft.Json;
    using UnityEngine;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class StringData : SaveObjectData
    {
        [SerializeField, JsonProperty("Value")] public string value;

        public StringData(uint id) : base(id) { }
    }
}