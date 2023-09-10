using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace XFramework.Editor {
    public class AssetUtil {


        public static void CreateScriptObject(Type type, string assetPath) {
            var obj = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(obj, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static void CreateScriptObjectAndTypeName(Type type, string assetPath, bool isSelect = false) {
            var obj = ScriptableObject.CreateInstance(type);
            string path = $"{assetPath}/{type.Name}.asset";
            if (File.Exists(path)) {
                path = $"{assetPath}/{type.Name}_{DateTime.Now.Ticks}.asset";
            }
            AssetDatabase.CreateAsset(obj, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (isSelect) Selection.activeObject = obj;
        }
    }

}