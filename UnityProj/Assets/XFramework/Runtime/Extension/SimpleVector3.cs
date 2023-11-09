
using Newtonsoft.Json;
using System;
using UnityEngine;
namespace XFramework {

    [Serializable]
    public struct SimpleVector3 {
        public float x; public float y; public float z;

        [JsonIgnore]
        public Vector3 Vector3 => new(x,y,z);
        [JsonIgnore]
        public Vector2 Vector2 => new(x,y);
        public static SimpleVector3 Zero => new() { x = 0,y = 0,z = 0 };
        public static SimpleVector3 One => new() { x = 1,y = 1,z = 1 };

    }

    [Serializable]
    public class SimpleVector3Int {
        public int x; public int y; public int z;

        [JsonIgnore]
        public Vector3Int Vector3Int => new(x,y,z);
        [JsonIgnore]
        public Vector2Int Vector2Int => new(x,y);
        public static SimpleVector3Int Zero => new() { x = 0,y = 0,z = 0 };
        public static SimpleVector3Int One => new() { x = 1,y = 1,z = 1 };
    }

}
