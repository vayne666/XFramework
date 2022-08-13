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
        [HorizontalGroup]
        [ReadOnly]
        [LabelText("当前版本:")]
        public string curVersionStr;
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

        private VersionCode curVersionCode;
        private VersionCode nextVersionCode;


        protected override void OnEnable() {
            base.OnEnable();
        }


        public override void OnChannelChange() {
            buildPath = EditorUtil.AssetParentPath + "Bundle/" + channel;
            curVersionCode = BuildTools.GetVersionCode(channel);
            if (curVersionCode.version == 0) {
                nextVersionCode = new VersionCode(10000000);
                curVersionStr = curVersionCode.ToString();
                nextVersionStr = nextVersionCode.ToString();
            } else {
                nextVersionCode = new VersionCode(curVersionCode.version + 1);
                UpdateVersion();
            }
        }



        private void UpdateVersion() {
            if (curVersionCode.version == 0) return;
            if (isRebuildCurVersion) {
                nextVersionCode.version = curVersionCode.version;
            } else {
                if (isForceInstall) {
                    var ver = 10000000 + (curVersionCode.MidValue + 1) * 10000;
                    nextVersionCode.version = ver;
                } else {
                    nextVersionCode.version = curVersionCode.version + 1;
                }

            }
            curVersionStr = curVersionCode.ToString();
            nextVersionStr = nextVersionCode.ToString();
        }

        private void OnRebuildCurVersion() {
            if (curVersionCode.version == 0) return;
            if (isRebuildCurVersion) {
                nextVersionCode = curVersionCode;

            } else {
                nextVersionCode.version = curVersionCode.version + 1;
            }
            ChangeVersionStr();
        }

        private void OnForceInstall() {
            if (curVersionCode.version == 0) return;
            if (isForceInstall) {
                var ver = 10000000 + (curVersionCode.MidValue + 1) * 10000;
                nextVersionCode.version = ver;
                nextVersionStr = nextVersionCode.ToString();
            } else {
                OnRebuildCurVersion();
            }
            ChangeVersionStr();
        }

        private void ChangeVersionStr() {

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
            XLog.Log("====>start build");
            BuildBundle.Build(buildBundleParam);
            XLog.Log("====>end build");

        }

    }
}
