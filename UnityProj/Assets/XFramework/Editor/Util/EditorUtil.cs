using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using System.Text;
using System.Linq;
using System.Collections.Generic;

namespace XFramework.Editor {
    public static class EditorUtil {
        private static string projPath = string.Empty;

        public static string ProjPath {
            get {
                if (projPath == string.Empty) {
                    DirectoryInfo directoryInfo = new(Application.dataPath);
                    projPath = directoryInfo.Parent.FullName + "\\";
                }
                return projPath;
            }
        }

        public static void OpenFolder(string path) {
            XLog.Info($"OpenFolder:{path}");
            if (Directory.Exists(path)) {
                System.Diagnostics.Process.Start("Explorer.exe",path);
            } else {
                Debug.LogError($"要打开的文件夹不存在：{path}");
            }
        }

        public static string SystemPath2UnityPath(string path) {
            var start = path.IndexOf("Assets",StringComparison.Ordinal);
            return path[start..].Replace(@"\","/");
        }


        public static void CheckMissingPrefab() {
            CheckMissingPrefab(new string[] { Application.dataPath });
        }

        public static void CheckMissingPrefab(string[] paths) {
            StringBuilder stringBuilder = new StringBuilder();
            EditorUtility.DisplayProgressBar("Check missing","StartCheck",0);
            var assets = AssetDatabase.FindAssets("t:Prefab",paths);
            var len = assets.Length;
            for (int i = 0; i < len; i++) {
                EditorUtility.DisplayProgressBar("Check missing","Check...",i / len);
                var assetPath = AssetDatabase.GUIDToAssetPath(assets[i]);
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            }
        }

        private static void CheckMissingPrefab(string assetPath,GameObject go,StringBuilder stringBuilder) {
            if (go.name.Contains("Missing Prefab")) {
                stringBuilder.AppendLine(assetPath);
                return;
            }

            for (int i = 0; i < go.transform.childCount; ++i) {
                CheckMissingPrefab(assetPath,go.transform.GetChild(i).gameObject,stringBuilder);
            }
        }


        public static UnityEngine.Object GetSelectionObj() {
            var objs = Selection.objects;
            if (objs == null || objs.Length == 0) return null;
            return objs[0];
        }



        #region UI



        #endregion


        #region Symbol
        public static void AddDefineSymbol(string symbol) {
            var list = GetDefineSymbols();
            if (list.Contains(symbol)) {
                list.Remove(symbol);
            }
            SetDefineSymbols(list.ToArray());
        }

        public static void RemoveDefineSymbol(string symbol) {
            var list = GetDefineSymbols();
            if (!list.Contains(symbol)) {
                list.Add(symbol);
            }
            SetDefineSymbols(list.ToArray());
        }

        public static List<string> GetDefineSymbols() {
            var group = EditorUserBuildSettings.selectedBuildTargetGroup;
            string[] current = new string[30];
            List<string> res = new List<string>();
            PlayerSettings.GetScriptingDefineSymbolsForGroup(group,out current);
            foreach (var item in current) {
                if (string.IsNullOrEmpty(item)) break;
                res.Add(item);
            }
            return res;
        }

        public static void SetDefineSymbols(string[] symbols) {
            PlayerSettings.SetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup,symbols);
        }

        #endregion
    }
}