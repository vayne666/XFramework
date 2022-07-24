using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using System.Reflection;
using System.Text;

namespace XEditor {
    public class EditorUtil {

        private static string _assetParentPath = string.Empty;
        public static string AssetParentPath {
            get {
                if (_assetParentPath == string.Empty) {
                    var path = Application.dataPath;
                    _assetParentPath = path.Substring(0, path.Length - 6);
                }
                return _assetParentPath;
            }
        }

        public static void OpenFolder(string path) {
            if (Directory.Exists(path)) {
                System.Diagnostics.Process.Start("Explorer.exe", path);
            } else {
                Debug.LogError($"要打开的文件夹不存在：{path}");
            }
        }

        public static void CheckMissingPrefab() {
            CheckMissingPrefab(new string[] { Application.dataPath });
        }

        public static void CheckMissingPrefab(string[] paths) {
            StringBuilder stringBuilder = new StringBuilder();
            EditorUtility.DisplayProgressBar("Check missing", "StartCheck", 0);
            var assets = AssetDatabase.FindAssets("t:Prefab", paths);
            var len = assets.Length;
            for (int i = 0; i < len; i++) {
                EditorUtility.DisplayProgressBar("Check missing", "Check...", i / len);
                var assetPath = AssetDatabase.GUIDToAssetPath(assets[i]);
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

            }
        }

        private static void CheckMissingPrefab(string assetPath, GameObject go, StringBuilder stringBuilder) {
            if (go.name.Contains("Missing Prefab")) {
                stringBuilder.AppendLine(assetPath);
                return;
            }

            for (int i = 0; i < go.transform.childCount; ++i) {
                CheckMissingPrefab(assetPath, go.transform.GetChild(i).gameObject, stringBuilder);
            }
        }





    }
}