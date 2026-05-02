namespace Space.Data
{
    using System;
    using Newtonsoft.Json;
    using UnityEngine;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class ByteData : SaveObjectData
    {
        [SerializeField, JsonProperty("Value")] public byte value;

        public ByteData(uint id) : base(id) {}
    }
}