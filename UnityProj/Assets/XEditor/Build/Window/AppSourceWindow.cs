using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using XFrame;

namespace XEditor {
    public class AppSourceWindow : OdinEditorWindow {

        [Sirenix.OdinInspector.FilePath]
        public string appSourceFilePath;
        public bool isAllAssets;

        protected override void OnEnable() {
            base.OnEnable();
            appSourceFilePath = "Assets/EditorConfig/AppSource.txt";
        }


        [Button("BuildAll",ButtonSizes.Large)]
        public void GenAll() {
            var channel = ChannelConfig.Ins.Current.channelName;
            if (isAllAssets) {
                BuildTools.GenAppSourceFileListAll(channel);
            } else {
                BuildTools.GenAppSourceFileList(ChannelConfig.Ins.Current.channelName,appSourceFilePath);
            }
        }


        [Button("生成首包文件列表",ButtonSizes.Large)]
        public void GenAppSource() {

        }

        [Button("复制首包文件",ButtonSizes.Large)]
        public void CopyAppSource() {
            if (isAllAssets) {
                if (EditorUtility.DisplayDialog("提示","是否复制全部文件进首包","确认")) {
                }
            } else {

            }
        }




    }
}
