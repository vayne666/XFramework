using UnityEngine;

namespace XFramework {

    public class GlobalConfig<T> : ScriptableObject where T : GlobalConfig<T>, new() {
        private static T instance;

        public static T Ins {
            get {
                if (instance != null) return instance;
                var name = typeof(T).Name;
                XLog.Info($"Load GlobalConfig:{name}",LogColor.cyan);
                instance = Resources.Load<T>(name);
                if (instance != null) return instance;
#if UNITY_EDITOR
                instance = CreateAssets<T>();
#endif
                return instance;
            }
        }

#if UNITY_EDITOR

        public static T1 CreateAssets<T1>() where T1 : ScriptableObject {
            var path = $"Assets/XFramework/Resources/{typeof(T1).Name}.asset";
            var ins = Resources.Load<T1>(path);
            if (ins == null) {
                ins = ScriptableObject.CreateInstance<T1>();
                UnityEditor.AssetDatabase.CreateAsset(ins,path);
                UnityEditor.AssetDatabase.SaveAssets();
                UnityEditor.AssetDatabase.Refresh();
            }
            return ins;
        }

#endif
    }
}