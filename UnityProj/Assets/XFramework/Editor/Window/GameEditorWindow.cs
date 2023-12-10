using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;
using XFramework;


namespace XFramework.Editor {
    class GameEditorWindow : OdinMenuEditorWindow {
        [MenuItem(EditorConst.EditorMenuRoot + "GameWindow %#W",false,0)]
        private static void OpenWindow() {
            var window = GetWindow<GameEditorWindow>();
            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800,600);
        }

        protected override OdinMenuTree BuildMenuTree() {
            OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true) {
                // { "GameWindow", this }, // Draws the 
            };
            tree.Add("打包Bundle",ScriptableObject.CreateInstance<BuildBundleWindow>());
            tree.Add("打包App",ScriptableObject.CreateInstance<BuildAppWindow>());
            tree.Add("编辑器配置",GameEditorConfig.Instance);
            //tree.AddAssetAtPath("E AB预览", EditorDefin.BundleConfigPath);
            //tree.AddAssetAtPath("B 游戏编辑器设置", EditorDefin.GameEditorSettingPath);
            //tree.Add("B 游戏编辑器设置", GameEditorSetting.Instance);
            tree.Add("打包规则设置",BundleConfig.Instance);
            //tree.Add("D AssetBundle", BundleBuildSetting.Instance);
            //tree.Add("E 游戏发布设置", PlatformBuildSetting.Instance);
            tree.Add("资源导入设置",AssetImportSettings.Instance);
            tree.Add("运行时配置/基础配置",GameConfig.Ins);
            tree.Add("运行时配置/渠道配置",ChannelConfig.Ins);

            tree.Add("工具/Symbols",new SymbolDefineEditorWindow());
            tree.Add("工具/替换字体",new FontReplaceWindow());
            tree.Add("工具/替换Shader",new ShaderReplaceWindow());
            //tree.SortMenuItemsByName();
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