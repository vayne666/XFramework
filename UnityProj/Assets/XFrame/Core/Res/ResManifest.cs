using System.Collections.Generic;
using UnityEngine;
namespace XFrame {
    public class ResManifest : IResManifest {

        Dictionary<string, string> assetName2BundleName = new Dictionary<string, string>();
        Dictionary<string, string[]> bundleDependencies = new Dictionary<string, string[]>();

        public string GetBundleNameByAssetName(string assetName) {
            if (assetName2BundleName.TryGetValue(assetName, out var bundleName)) {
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
                    XLog.LogError("Not Find ResManifest");
                    return;
                }
                data = text.bytes;
            }
            DeserializableData(data);
        }

        private void DeserializableData(byte[] data) {
            assetName2BundleName.Clear();
            bundleDependencies.Clear();
            using (ByteBuff buff = new(data)) {
                var len = buff.ReadInt();
                BundleInfo[] bundleInfos = new BundleInfo[len];
                for (int i = 0; i < len; i++) {
                    bundleInfos[i] = new BundleInfo();
                    bundleInfos[i].Deserializable(buff);
                }
            }
        }

    }

    public class BundleInfo {
        public string bundleName;
        public string[] assetNames;
        public string[] bundleDependencies;

        public void Serializable(ByteBuff byteBuff) {
            byteBuff.WriteString(bundleName);
            byteBuff.WriteStringArray(assetNames);
            byteBuff.WriteStringArray(bundleDependencies);
        }
        public void Deserializable(ByteBuff byteBuff) {
            bundleName = byteBuff.ReadString();
            assetNames = byteBuff.ReadStringArray();
            bundleDependencies = byteBuff.ReadStringArray();
        }

    }

}
