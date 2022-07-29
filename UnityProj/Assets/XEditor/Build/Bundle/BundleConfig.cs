using System.Collections.Generic;
using System.IO;
using Sirenix.Utilities;
using Sirenix.OdinInspector;
using UnityEditor;

// ReSharper disable All
namespace XEditor {
    public enum PackType {
        Single,
        Folder,
        FolderRecursively,
    }

    [GlobalConfig("Assets/EditorConfig/Bundle/")]
    public class BundleConfig : GlobalConfig<BundleConfig> {
        public string bundleExt;
        public List<BundleConfigItem> items;


        [Button("Test")]
        public void Test() {
            List<string> files = new List<string>();
            GetAssetBundleBuilds(out files);
        }

        public AssetBundleBuild[] GetAssetBundleBuilds(out List<string> rawFiles) {
            List<AssetBundleBuild> bundles = new List<AssetBundleBuild>();
            if (items != null) {
                foreach (BundleConfigItem item in items) {
                    switch (item.packType) {
                        case PackType.Single:
                            GetBuildBySingle(item, bundles);
                            break;
                        case PackType.Folder:
                            break;
                        case PackType.FolderRecursively:
                            break;
                        default:
                            break;
                    }
                }
            }

            rawFiles = null;
            return null;
        }

        private void GetBuildBySingle(BundleConfigItem item, List<AssetBundleBuild> builds) {
            var files = XFrame.FileUtil.GetFilesByPath(item.path, item.searchType, SearchOption.AllDirectories);
            foreach (var file in files) {
                UnityEngine.Debug.Log($"file:{file}");
                var path = FileUtil.GetLogicalPath(file);
                UnityEngine.Debug.Log(path);
            }
        }
    }


    [System.Serializable]
    public class BundleConfigItem {
        [FolderPath] public string path;
        public PackType packType;
        public bool isRawAssets;
        public string searchType;
    }
}