
using Newtonsoft.Json;
using System;
using UnityEngine;
namespace XFramework {

    [Serializable]
    public struct SimpleVector2 {
        public float x; public float y;

        [JsonIgnore]
        public Vector3 Vector3 => new(x,y,0);
        [JsonIgnore]
        public Vector2 Vector2 => new(x,y);

        public static SimpleVector2 Zero => new() { x = 0,y = 0 };
        public static SimpleVector2 One => new() { x = 1,y = 1 };

    }

    [Serializable]
    public class SimpleVector2Int {
        public int x; public int y;

        [JsonIgnore]
        public Vector3Int Vector3Int => new(x,y,0);
        [JsonIgnore]
        public Vector2Int Vector2Int => new(x,y);
        public static SimpleVector2Int Zero => new() { x = 0,y = 0 };
        public static SimpleVector2Int One => new() { x = 1,y = 1 };
    }

}
