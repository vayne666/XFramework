using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using XFrame;
using System.Linq;

namespace XEditor {
    public class BuildWindow : OdinEditorWindow {

        [LabelText("保存路径")]
        [ReadOnly]
        public string buildPath;
        [LabelText("是否上传到测试地址")]
        public bool isUpload;

        [LabelText("是否加密Bundle")]
        public bool isEncrypt;

        [OnValueChanged("OnChannelChange")]
        [ValueDropdown("channels")]
        public string channel;
        private List<string> channels;

        [LabelText("当前版本")]
        [ReadOnly]
        public string curVersion;


        protected VersionData versionData;


        protected override void OnEnable() {
            base.OnEnable();
            channels = new List<string>();
            GameEditorConfig.Instance.channels.ForEach(c => channels.Add(c.name));
            if (channels.Count > 0) {
                channel = channels[0];
                OnChannelChange();
            }

        }

        public virtual void OnChannelChange() {
            versionData = BuildTools.GetVersionData(channel);
            if (versionData == null) {
                curVersion = "first";
            } else {
                curVersion = versionData.ToString();
            }
        }

    }
}
