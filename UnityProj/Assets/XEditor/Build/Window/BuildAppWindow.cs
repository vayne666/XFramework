using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using XFrame;
using System.Linq;

namespace XEditor {
    public class BuildAppWindow : BuildWindow {

        [LabelText("是否开启调试")]
        public bool isDebug;

        [LabelText("是否拷贝渠道SDK")]
        public bool isCopySdk;

        [LabelText("是否包含全部资源")]
        public bool isAllAssets;

        [LabelText("是否提审包")]
        public bool isCheck;


        [LabelText("首包文件列表")]
        public string appAssetsFilePath;

        protected override void OnEnable() {
            base.OnEnable();
        }

        public override void OnChannelChange() {
            base.OnChannelChange();
            buildPath = EditorUtil.AssetParentPath + "Build/" + channel;
        }



        [Button("Build", ButtonSizes.Large)]
        public void Build() {
            XLog.Info("build");
        }
    }
}
