using System.Collections.Generic;
using System.IO;
using Sirenix.Utilities;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace XFramework.Editor {
    public enum PackType {
        Single,
        Folder,
        FolderRecursively,
    }

    [Sirenix.Utilities.GlobalConfig("Assets/XFramework/EditorConfig/Bundle/")]
    public class BundleConfig : Sirenix.Utilities.GlobalConfig<BundleConfig> {
        [TableList(AlwaysExpanded = true)]
        public List<BundleConfigItem> items;


        [Button("Print Layout")]
        public void PrintLayOut() {
            BundleLayout gen = new BundleLayout(items);
            var str = gen.GetAllAssetInfo();
            UnityEngine.Debug.Log(str);

        }

        [Button("Test Build")]
        public void TestBuild() {

            BuildBundleParam buildBundleParam1 = new BuildBundleParam();
            buildBundleParam1.isAppendHash = false;
            buildBundleParam1.isUseCache = true;
            buildBundleParam1.target = BuildTarget.Android;
            buildBundleParam1.compression = BuildCompression.LZ4;
            buildBundleParam1.bundleLayout = new BundleLayout(items);
            buildBundleParam1.path = @"D:\\SelfProj\\XFramework\\UnityProj\\Bundle\\and\\";
            buildBundleParam1.version = 1;
            buildBundleParam1.updatePath = @"D:\\SelfProj\\XFramework\\UnityProj\\Update\\and\\";
            BuildBundle.Build(buildBundleParam1);
            //BundleLayout gen = new BundleLayout(items);
            //var str = gen.GetAllAssetInfo();
            //UnityEngine.Debug.Log(str);

        }

        [Button("Test Build2")]
        public void TestBuild2() {

            BuildBundleParam buildBundleParam1 = new BuildBundleParam();
            buildBundleParam1.isAppendHash = false;
            buildBundleParam1.isUseCache = true;
            buildBundleParam1.target = BuildTarget.Android;
            buildBundleParam1.compression = BuildCompression.LZ4;
            buildBundleParam1.bundleLayout = new BundleLayout(items);
            buildBundleParam1.path = @"D:\\SelfProj\\XFramework\\UnityProj\\Bundle\\and\\";
            buildBundleParam1.version = 2;
            buildBundleParam1.updatePath = @"D:\\SelfProj\\XFramework\\UnityProj\\Update\\and\\";
            BuildBundle.Build(buildBundleParam1);
            //BundleLayout gen = new BundleLayout(items);
            //var str = gen.GetAllAssetInfo();
            //UnityEngine.Debug.Log(str);

        }


        private void GetBuildBySingle(BundleConfigItem item,List<AssetBundleBuild> builds) {
            var files = XFramework.XFileUtil.GetFiles(item.path,item.searchType,SearchOption.AllDirectories);
            foreach (var file in files) {
                UnityEngine.Debug.Log($"file:{file}");
                var path = UnityEditor.FileUtil.GetLogicalPath(file);
                UnityEngine.Debug.Log(path);
            }
        }
    }


    [System.Serializable]
    public class BundleConfigItem {
        [FolderPath] public string path;

        [TableColumnWidth(100,Resizable = false)]
        public PackType packType;
        [TableColumnWidth(100,Resizable = false)]
        public bool isRaw;
        [TableColumnWidth(100,Resizable = false)]
        public bool isAddress;
        public string searchType;
    }
}