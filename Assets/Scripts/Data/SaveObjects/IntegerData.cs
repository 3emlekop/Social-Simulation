namespace Space.Data
{
    using System;
    using Newtonsoft.Json;
    using UnityEngine;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class IntegerData : SaveObjectData
    {
        [SerializeField, JsonProperty("Value")] public int value = 0;

        public IntegerData(uint id) : base(id) { }
    }
}