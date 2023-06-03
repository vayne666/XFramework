using System.Collections.Generic;
using UnityEngine;
namespace XFrame {
    public class ResManifest : IResManifest {

        Dictionary<string,string> assetName2BundleName = new Dictionary<string,string>();
        Dictionary<string,string[]> bundleDependencies = new Dictionary<string,string[]>();

        public string GetBundleNameByAssetName(string assetName) {
            if (assetName2BundleName.TryGetValue(assetName,out var bundleName)) {
                return bundleName;
            }
            return null;
        }

        public string[] GetDependenciesByBundleName(string bundleName) {
            return null;
        }

        public void Init() {
            var path = AppConst.CachePath + AppConst.Manifest;
            var data = FileUtil.ReadAllBytes(path);
            if (data == null) {
                var text = Resources.Load<TextAsset>(AppConst.Manifest);
                if (text == null) {
                    XLog.Error("Not Find ResManifest");
                    return;
                }
                data = text.bytes;
            }
            DeserializableData(data);
        }
        private void DeserializableData(byte[] data) {
            using (ByteBuff buff = new(data)) {
                var len = buff.ReadInt();
                for (int i = 0; i < len; i++) {
                    string bundleName = buff.ReadString();
                    string[] assetNames = buff.ReadStringArray();
                    string[] deps = buff.ReadStringArray();

                    if (deps != null) {
                        bundleDependencies[bundleName] = deps;
                    }

                    if (assetNames != null) {
                        foreach (var item in assetNames) {
                            assetName2BundleName[item] = bundleName;
                        }
                    }

                }
            }
        }

        public bool IsInAppSource(string path) {
            return false;
        }

    }


}
