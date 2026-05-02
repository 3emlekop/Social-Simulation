namespace Space.Data
{
    using System;
    using Newtonsoft.Json;
    using UnityEngine;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class SaveObjectData
    {
        [SerializeField, JsonProperty("ID")] private uint id;

        public uint ID
        {
            get => id;
            set => id = id == 0 ? value : id;
        }

        public SaveObjectData(uint id)
        {
            this.id = id;
        }
    }
}