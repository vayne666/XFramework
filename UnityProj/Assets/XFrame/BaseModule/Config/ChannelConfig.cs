using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {


    public class ChannelConfig : GlobalConfig<ChannelConfig> {


#if UNITY_EDITOR
        [UnityEditor.MenuItem(AppConst.CofigMenuPath + "ChannelConfig")]
        private static void Create() {
            CreateAssets<ChannelConfig>();
        }
#endif


        public string curChannel;

        private Channel current;
        public Channel Current {
            get {
                if ((current == null || string.IsNullOrEmpty(current.channelName)) && channels != null && !string.IsNullOrEmpty(curChannel)) {
                    foreach (var channel in channels) {
                        if (channel.channelName == curChannel) {
                            current = channel; break;
                        }
                    }
                }
                return current;
            }
        }

        public List<Channel> channels;
    }

    [Serializable]
    public class Channel {
        public string channelName;
        public string appName;
        public string appDisplayName;
        public string appIdentifier;
        public string splashPath;
        public string iconPath;
        public string sdkPath;
        public string cdnUrl;   //版本文件地址
        public string webUrl;   //
        public string logUrl;   //日志上传地址
    }

}
