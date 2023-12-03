using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using XFramework;
using System.Linq;
using System.IO;

namespace XFramework.Editor {
    public class BuildAppWindow : BuildWindow {


        [OnValueChanged("OnTargetChannelChange")]
        [ValueDropdown("channels")]
        [LabelText("发布渠道")]
        public string targetChannel;



        [LabelText("是否包含全部资源")]
        public bool isAllAssets;


        [LabelText("首包文件列表")]
        public string appAssetsFilePath;


        [LabelText("是否开启调试")]
        public bool isDebug;

        [LabelText("APP保存路径")]
        [ReadOnly]
        public string appPath;

        public bool isDev;

        public bool isProfiler;

        public bool isDeepProfiler;

        protected override void OnEnable() {
            base.OnEnable();
            if (channels.Count > 0) {
                targetChannel = channels[0];
                OnTargetChannelChange();
            }
        }

        public void OnTargetChannelChange() {
            appPath = EditorUtil.ProjPath + EditorConst.BuildPath + targetChannel;
        }



        [Button("Build",ButtonSizes.Large)]
        public void Build() {
            BuildAppParam buildAppParam = BuildAppParam.GetByChannel(channelConfig);

            buildAppParam.isAllAsset = isAllAssets;
            buildAppParam.isDebug = isDebug;
            buildAppParam.isDev = isDev;
            buildAppParam.isProfiler = isProfiler;
            buildAppParam.isDeepProfilr = isDeepProfiler;
            if (versionData == null) {
                versionData = new VersionData();
            }
            buildAppParam.versiondata = versionData;
            BuildApp.Build(buildAppParam);
        }

        [HorizontalGroup("Copy")]
        [Button("复制文件到首包",ButtonSizes.Large)]
        public void CopyAppSource() {
            if (isAllAssets) {
                if (EditorUtility.DisplayDialog("提示","是否复制全部文件进首包","确认")) {
                    BuildTools.CopyAppSourceAll(assetChannel);
                }
            } else {
                BuildTools.CopyAppSource(assetChannel);
            }
        }

        [HorizontalGroup("Copy")]
        [Button("复制全部文件到首包",ButtonSizes.Large)]
        public void CopyAllToAppSource() {
            if (EditorUtility.DisplayDialog("提示","是否复制全部文件进首包","确认")) {
                BuildTools.CopyAppSourceAll(assetChannel);
            }
        }

        [Button("打开发布目录",ButtonSizes.Large)]
        public void OpenBuildFolder() {
            var path = Path.GetFullPath(appPath) + $"\\{BuildTools.BuildTimeFolder}\\";
            EditorUtil.OpenFolder(path);
        }



    }
}
