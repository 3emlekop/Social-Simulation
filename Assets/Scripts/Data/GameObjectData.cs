namespace Data
{
    using System;
    using Newtonsoft.Json;
    using UnityEngine;

    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public class GameObjectData
    {
        [SerializeField, JsonProperty("PosX")] private float posX;
        [SerializeField, JsonProperty("PosY")] private float posY;
        [SerializeField, JsonProperty("PosZ")] private float posZ;

        public Vector3 Position
        {
            get => new Vector3(posX, posY, posZ);
            set
            {
                posX = value.x;
                posY = value.y;
                posZ = value.z;
            }
        }
    }
}
