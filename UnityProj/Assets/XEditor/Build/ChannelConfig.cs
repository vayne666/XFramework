using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Newtonsoft.Json;
using System.Linq;

namespace XEditor {
    public class ChannelConfig1 {
        Dictionary<string, Dictionary<string, string>> jsonData = new Dictionary<string, Dictionary<string, string>>();

        private Dictionary<string, string> curChannel;
        private string channelName;
        public string ChannelName {
            get {
                return channelName;
            }
            set {
                channelName = value;
                if (jsonData.ContainsKey(channelName)) {
                    curChannel = jsonData[channelName];
                }
            }
        }

        public ChannelConfig1() {
            var path = EditorUtil.ProjPath + EditorConst.SdkConfigPath;
            var json = XFrame.FileUtil.ReadAllText(path);
            if (string.IsNullOrEmpty(json)) {
                Debug.LogError("sdk config not find");
                return;
            }
            jsonData = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(json);
        }

        public List<string> Channels => jsonData.Keys.ToList();

        public string AppName => GetCurChannelValue("appName");
        public string AppDisplayName => GetCurChannelValue("appDisplayName");
        public string AppIdentifier => GetCurChannelValue("appIdentifier");
        public string SplashPath => GetCurChannelValue("splashPath");
        public string IconPath => GetCurChannelValue("iconPath");
        public string SdkPath => GetCurChannelValue("sdkPath");






        public string GetCurChannelValue(string key) {
            if (curChannel == null) return string.Empty;
            curChannel.TryGetValue(key, out string res);
            return res;
        }





        [MenuItem("Test/Json")]
        public static void Save() {
            //Dictionary<string, Dictionary<string, string>> jsonData = new Dictionary<string, Dictionary<string, string>>();
            //Dictionary<string, string> data1 = new Dictionary<string, string>();
            //data1["name"] = "channel1";
            //data1["appName"] = "dsadasda";
            //data1["bundleId"] = "fsafdasd";
            //jsonData[data1["name"]] = data1;

            //Dictionary<string, string> data2 = new Dictionary<string, string>();
            //data2["name"] = "channel2";
            //data2["appName"] = "ggfggfg";
            //data2["bundleId"] = "gkfodgkodfgj";
            //jsonData[data2["name"]] = data2;
            //var str = JsonConvert.SerializeObject(jsonData);
            //Debug.Log(str);

        }

        [MenuItem("Test/ReadJson")]
        public static void ReadJson() {
            var path = EditorUtil.ProjPath +"SDK\\sdkConfig.json";
            var json = XFrame.FileUtil.ReadAllText(path);
            Debug.Log(json);
            var data = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(json);
            Debug.Log(data["projTestAnd"]["name"]);
        }

    }
}

