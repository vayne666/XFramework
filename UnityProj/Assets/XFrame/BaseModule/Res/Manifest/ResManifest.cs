using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace XFrame {
    public class ResManifest : Singleton<ResManifest>, IResManifest {
        readonly Dictionary<string,string> assetName2BundleName = new();
        readonly Dictionary<string,string[]> bundleDependencies = new();
        readonly Dictionary<string,string> rawAsset;
        public ResManifest() {
            var appMainfest = Resources.Load<TextAsset>(Path.GetFileNameWithoutExtension(AppConst.Manifest));
            if (appMainfest != null) {
                DeserializableData(appMainfest.bytes);
            }
        }

        public string GetBundleName(string assetName) {
            if (assetName2BundleName.TryGetValue(assetName,out var bundleName)) {
                return bundleName;
            }
            return null;
        }

        public string[] GetDependencies(string bundleName) {
            if (bundleDependencies.TryGetValue(bundleName,out var depends)) {
                return depends;
            }
            return null;
        }

        public void LoadLocalManifest() {
            var path = AppConst.CachePath + AppConst.Manifest;
            var data = FileUtil.ReadAllBytes(path);
            if (data == null) {
                return;
            }
            DeserializableData(data);
        }
        public void DeserializableData(byte[] data) {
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

        public bool CheckBundle(string name) {
            return false;
        }

        public bool IsExist(string assetName) {
            return GetBundleName(assetName) != null;
        }
    }

    

}
