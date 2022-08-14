using UnityEngine;

namespace XFrame {
    public class GameConfig : ScriptableObject {
        private static GameConfig instance;

        public static GameConfig Instance {
            get {
                if (instance != null) return instance;
                var name = nameof(GameConfig);
                instance = Resources.Load<GameConfig>(name);
#if UNITY_EDITOR
                if (instance != null) return instance;
                instance = ScriptableObject.CreateInstance<GameConfig>();
                var path = $"Assets/Resources/{nameof(GameConfig)}.asset";
                UnityEditor.AssetDatabase.CreateAsset(instance, path);
                UnityEditor.AssetDatabase.SaveAssets();
                UnityEditor.AssetDatabase.Refresh();
#endif

                return instance;
            }
        }

        public string resRootPath;
        public bool isEditorAsset;
        public bool isHotUpdate;
        public LogLevel logLevel;
        public string webUrl;
        public string cdn;
        public string buildTime;
    }
}