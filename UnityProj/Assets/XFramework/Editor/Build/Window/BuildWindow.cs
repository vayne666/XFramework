using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using XFramework;
using System.Linq;
using UnityEngine;
using System.Xml;

namespace XFramework.Editor {
    public class BuildWindow : OdinEditorWindow {

        [LabelText("保存路径")]
        [ReadOnly]
        public string buildPath;
        [LabelText("是否上传到测试地址")]
        public bool isUpload;



        [OnValueChanged("OnAssetChannelChange")]
        [ValueDropdown("channels")]
        [LabelText("资源渠道")]
        public string assetChannel;


        protected List<string> channels;

        [LabelText("当前版本")]
        [ReadOnly]
        public string curVersion;


        protected VersionData versionData;
        protected Channel channelConfig;

        protected override void OnEnable() {
            base.OnEnable();
            channels = new List<string>();
            channelConfig = ChannelConfig.Ins.Current;
            ChannelConfig.Ins.channels.ForEach(c => channels.Add(c.channelName));
            if (channels.Count > 0) {
                assetChannel = channels[0];
                OnAssetChannelChange();
            }

        }

        public virtual void OnAssetChannelChange() {
            versionData = BuildTools.GetVersionData(assetChannel);
            if (versionData == null) {
                curVersion = "first";
            } else {
                curVersion = versionData.ToString();
            }
            buildPath = EditorUtil.ProjPath + EditorConst.BundlePath + assetChannel;
        }

    }
}
