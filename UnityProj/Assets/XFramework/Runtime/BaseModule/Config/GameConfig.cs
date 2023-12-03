using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {


    public class GameConfig : GlobalConfig<GameConfig> {
        public bool isEditorAsset;
        public bool isAllAsset;
        public UpdateMode updateMode;
        public HotfixMode hotfixMode;
        public LogType logType;
        public Language language;
        public string buildTime;
        public bool isLogPanel;
        public int fakerLoading;

        #region PackageInfo 包体相关信息，以buildTime命名放在CDN

        [NonSerialized]
        private Dictionary<string,string> packageDatas;

        public bool IsReview => GetBool("review");

        public void SetPackageData(string text) {
            if (string.IsNullOrEmpty(text)) {
                packageDatas = XJsonUtil.ToObject<Dictionary<string,string>>(text);
            }
        }

        public string GetValue(string key) {
            string res = string.Empty;
            if (packageDatas != null) {
                packageDatas.TryGetValue(key,out res);
            }
            return res;
        }

        public bool GetBool(string key) {
            var t = GetValue(key);
            if (string.IsNullOrEmpty(t)) { return false; }
            bool.TryParse(t,out bool b);
            return b;
        }

        public int GetInt(string key) {
            var t = GetValue(key);
            if (string.IsNullOrEmpty(t)) { return 0; }
            int.TryParse(t,out int i);
            return i;
        }

        #endregion PackageInfo 包体相关信息，以buildTime命名放在CDN
    }
}