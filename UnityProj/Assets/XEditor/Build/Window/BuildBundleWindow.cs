using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using XFrame;
using System.Linq;
using UnityEngine;

namespace XEditor {
    public class BuildBundleWindow : BuildWindow {
        //[HorizontalGroup]
        //[ReadOnly]
        //[LabelText("当前版本:")]
        //public string curVersionStr;
        [HorizontalGroup]
        [ReadOnly]
        [LabelText("目标版本")]
        public string nextVersionStr;

        [OnValueChanged("UpdateVersion")]
        [LabelText("是否重打当前版本")]
        public bool isRebuildCurVersion;


        [OnValueChanged("UpdateVersion")]
        [LabelText("是否强更新包")]
        public bool isForceInstall;

        [LabelText("压缩方式")]
        BuildCompression buildCompression;

        [LabelText("")]



        private VersionData nextVersionData;

        protected override void OnEnable() {
            base.OnEnable();
        }


        public override void OnChannelChange() {
            base.OnChannelChange();
            nextVersionData = new VersionData();
            if (versionData != null) {
                nextVersionData.appVersion = versionData.appVersion;
                nextVersionData.resVersion = versionData.resVersion + 1;
                UpdateVersion();
            } else {
                nextVersionStr = nextVersionData.ToString();
            }
            buildPath = EditorUtil.AssetParentPath + EditorConst.BundleDirectory + channel;
        }



        private void UpdateVersion() {
            if (versionData == null) return;
            nextVersionData.resVersion = isRebuildCurVersion ? versionData.resVersion : versionData.resVersion + 1;
            nextVersionData.appVersion = isForceInstall ? versionData.appVersion + 1 : versionData.appVersion;
            nextVersionStr = nextVersionData.ToString();
        }



        [Button("Build", ButtonSizes.Medium)]
        public void Build() {
            BuildBundleParam buildBundleParam = new BuildBundleParam();
            buildBundleParam.channel = channel;
            buildBundleParam.isRebuildCurVersion = isRebuildCurVersion;
            buildBundleParam.isForceInstall = isForceInstall;
            buildBundleParam.isEncrypt = isEncrypt;
            buildBundleParam.buildCompression = buildCompression;
            buildBundleParam.bundleConfig = BundleConfig.Instance;
            XLog.Info("====>start build");
            BuildBundle.Build(buildBundleParam);
            XLog.Info("====>end build");

        }

    }
}
