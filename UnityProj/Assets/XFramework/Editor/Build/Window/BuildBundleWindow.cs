using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using XFramework;
using System.Linq;
using UnityEngine;

namespace XFramework.Editor {
    public class BuildBundleWindow : BuildWindow {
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
        public CompressionType buildCompression = CompressionType.Lz4HC;

        [LabelText("是否强制重新构建")]
        public bool isForceReBuild;




        private VersionData nextVersionData;




        protected override void OnEnable() {
            base.OnEnable();
        }


        public override void OnAssetChannelChange() {
            base.OnAssetChannelChange();
            nextVersionData = new VersionData();
            if (versionData != null) {
                nextVersionData.appBaseVersion = versionData.appBaseVersion;
                nextVersionData.appVersion = versionData.appVersion;
                nextVersionData.resVersion = versionData.resVersion + 1;
                UpdateVersion();
            } else {
                nextVersionStr = nextVersionData.ToString();
            }
        }



        private void UpdateVersion() {
            if (versionData == null) return;
            nextVersionData.resVersion = isRebuildCurVersion ? versionData.resVersion : versionData.resVersion + 1;
            nextVersionStr = nextVersionData.ToString();
        }



        [Button("Build",ButtonSizes.Medium)]
        public void Build() {
            BuildBundleParam buildBundleParam = GetBuildBundleParam();
            buildBundleParam.buildType = BuildType.Standard;
            BuildBundle.Build(buildBundleParam);
        }


        [HorizontalGroup("Build")]
        [Button("Build Bundle Only",ButtonSizes.Medium)]
        public void BuildBundleOnly() {
            BuildBundleParam buildBundleParam = GetBuildBundleParam();
            buildBundleParam.buildType = BuildType.Bundle;
            BuildBundle.Build(buildBundleParam);
        }



        [HorizontalGroup("Build")]
        [Button("Build Version Only",ButtonSizes.Medium)]
        public void BuildVersionOnly() {
            BuildBundleParam buildBundleParam = GetBuildBundleParam();
            buildBundleParam.buildType = BuildType.Version;
            BuildBundle.Build(buildBundleParam);
        }




        private BuildBundleParam GetBuildBundleParam() {
            BuildCompression compression = buildCompression switch {
                CompressionType.Lz4 => BuildCompression.LZ4Runtime,
                CompressionType.None => BuildCompression.Uncompressed,
                CompressionType.Lzma => BuildCompression.LZMA,
                CompressionType.Lz4HC => BuildCompression.LZ4,
                _ => BuildCompression.LZ4,
            };
            BuildBundleParam buildBundleParam = new() {
                version = nextVersionData.resVersion,
                bundleLayout = new BundleLayout(BundleConfig.Instance.items),
                path = BuildTools.GetBundlePath(assetChannel),
                updatePath = BuildTools.GetUpdatePath(assetChannel),
                compression = compression,
                target = EditorUserBuildSettings.activeBuildTarget,
                forceReBuild = isForceReBuild,
        };

            return buildBundleParam;
        }


}
}
