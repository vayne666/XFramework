using Sirenix.OdinInspector.Editor;
using System.Linq;
using UnityEngine;
using Sirenix.Utilities.Editor;
using Sirenix.Serialization;
using UnityEditor;
using Sirenix.Utilities;
using Sirenix.OdinInspector;
using System.IO;


namespace XEditor {
    class GameEditorWindow : OdinMenuEditorWindow {
        [MenuItem("Vayne/GameWindow %#W", false, 0)]
        private static void OpenWindow() {
            var window = GetWindow<GameEditorWindow>();
            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(1200, 600);
        }

        protected override OdinMenuTree BuildMenuTree() {
            OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true) {
                {
                    "A GameWindow", this
                }, // Draws the 
            };
            //tree.AddAssetAtPath("E AB预览", EditorDefin.BundleConfigPath);
            //tree.AddAssetAtPath("B 游戏编辑器设置", EditorDefin.GameEditorSettingPath);
            //tree.Add("B 游戏编辑器设置", GameEditorSetting.Instance);
            tree.Add("C 打包规则设置", BundleConfig.Instance);
            //tree.Add("D AssetBundle", BundleBuildSetting.Instance);
            //tree.Add("E 游戏发布设置", PlatformBuildSetting.Instance);
            tree.Add("F 资源导入设置", AssetImportSettings.Instance);
            tree.SortMenuItemsByName();
            return tree;
        }

        protected override void Initialize() {
            base.Initialize();
        }

        protected override void OnEnable() {
            //EditorDefin.CheckScriptObj();
            //BundleBuildSetting.Instance.OnShow();
        }


        //[Title("ILRuntime")]
        //[Button("生成CLR绑定", ButtonSizes.Medium)]
        //public void GenCLRBind() {
        //    ILRuntimeEditor.GenCode();
        //    EditorUtility.DisplayDialog("提示", "生成完成", "ok");
        //}


        ////[VerticalGroup("IL", 50)]
        //[Button("生成适配器代码代码", ButtonSizes.Medium)]
        //public void GenAdapterCode() {
        //    ILRuntimeEditor.GenAdapterCode();
        //}
    }


    //public class EditorBaseStting {
    //    public void SetData() {
    //        isILRuntimeMode = EditorPrefs.GetBool(EditorDefin.ILRuntimeModeKey);
    //        isAssetBundleMode = EditorPrefs.GetBool(EditorDefin.BundleModeKey);
    //    }


    //    private bool isILRuntimeMode;

    //    public bool IsILRuntimeMode {
    //        get {
    //            return isILRuntimeMode;
    //        }
    //        set {
    //            isILRuntimeMode = value;
    //            EditorPrefs.SetBool(EditorDefin.ILRuntimeModeKey, value);
    //        }
    //    }


    //    private bool isAssetBundleMode;

    //    public bool IsAssetBundleMode {
    //        get {
    //            return isAssetBundleMode;
    //        }
    //        set {
    //            isAssetBundleMode = value;
    //            EditorPrefs.SetBool(EditorDefin.BundleModeKey, value);
    //        }
    //    }
    //}
}