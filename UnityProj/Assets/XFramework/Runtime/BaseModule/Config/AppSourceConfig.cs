using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace XFramework {

    /// <summary>
    /// StreamingAssets文件列表
    /// </summary>
    public class AppSourceConfig : Singleton<AppSourceConfig> {
        private Dictionary<string,string> appSourceFiles;

        public AppSourceConfig() {
            appSourceFiles = new Dictionary<string,string>();
            var text = Resources.Load<TextAsset>(Path.GetFileNameWithoutExtension(AppConst.AppSource));
            if (text != null) {
                var lines = text.text.Split('\n');
                foreach (var line in lines) {
                    if (string.IsNullOrEmpty(line)) continue;
                    appSourceFiles[line] = "";
                }
            }
        }

        public bool IsExists(string path) {
            return appSourceFiles.TryGetValue(path,out var result);
        }

        public bool IsExists(string path,string hash) {
            if (appSourceFiles.TryGetValue(path,out var result)) {
                return hash == result;
            }
            return false;
        }

#if UNITY_EDITOR

        public static void WriteAppSource(string content) {
            var path = AppConst.ResourcesPath + AppConst.AppSource;
            File.WriteAllText(path,content);
            AssetDatabase.Refresh();
        }

#endif
    }
}