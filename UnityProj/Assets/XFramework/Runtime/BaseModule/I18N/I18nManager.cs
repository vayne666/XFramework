using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace XFramework {

    [Manager]
    public class I18nManager : Manager<I18nManager>, IManager, ILog {
        public const byte Flag = 32;
        private readonly Dictionary<string,string> id2Text = new();

        public string Tag => nameof(I18nManager);

        public void OnCreate() {
            //读取两份配置 先读resource, 再读cache，后者可以替换前者
            LoadInstallData();
        }

        public string GetText(string key) {
            string str = string.Empty;
            id2Text.TryGetValue(key,out str);
            return str;
        }

        public string GetTextFormat(string key,params object[] args) {
            var str = GetText(key);
            if (string.IsNullOrEmpty(str)) return string.Empty;
            return string.Format(str,args);
        }

        private void LoadInstallData() {
            var name = $"Language/{GameConfig.Ins.language}";
            var text = Resources.Load<TextAsset>(name);
            if (text != null) DeserializableByData(text.text);
        }

        public void LoadLocalData() {
            var name = $"Lang/{GameConfig.Ins.language}.txt";
            var text = XEngine.ResLoader.Load<TextAsset>(name);
            if (text != null) {
                DeserializableByData(text.text);
                XEngine.ResLoader.UnLoad(name);
            }
        }

        private void DeserializableByPath(string path) {
            var lines = File.ReadLines(path);
            foreach (var item in lines) {
                if (string.IsNullOrEmpty(item)) continue;
                ParseLine(item);
            }
        }

        private void DeserializableByData(string data) {
            var lines = data.Split('\n');
            foreach (var item in lines) {
                if (string.IsNullOrEmpty(item)) continue;
                ParseLine(item);
            }
        }

        public void ParseLine(string str) {
            for (int i = 0; i < str.Length; i++) {
                if (str[i] != Flag) {
                    continue;
                }
                var key = str[..i];
                var value = str[(i + 1)..];
                id2Text[key] = value;
                //XLog.Info($"ParseLine : input: {str} key:{key}|value:{value}");
                return;
            }
        }
    }
}