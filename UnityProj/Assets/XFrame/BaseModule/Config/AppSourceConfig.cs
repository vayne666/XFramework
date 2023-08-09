using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {
    /// <summary>
    /// StreamingAssets文件列表
    /// </summary>
    public class AppSourceConfig : Singleton<AppSourceConfig> {
        Dictionary<string,string> appSourceFiles;
        public AppSourceConfig() {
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

    }
}
