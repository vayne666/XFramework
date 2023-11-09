using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace XFramework {

    public class ResManifest : Singleton<ResManifest>, IResManifest {
        private readonly Dictionary<string,string> assetName2BundleName = new();
        private readonly Dictionary<string,string[]> bundleDependencies = new();
        private Dictionary<string,string> rawAsset;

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
            var data = XFileUtil.ReadAllBytes(path);
            if (data == null) {
                return;
            }
            DeserializableData(data);
        }

        public void DeserializableData(byte[] data) {
            using (ByteBuff buff = new(data)) {
                var len = buff.ReadInt();
                var rawLen = buff.ReadInt();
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
                rawAsset = new Dictionary<string,string>(rawLen);
                for (int i = 0; i < rawLen; i++) {
                    rawAsset.Add(buff.ReadString(),buff.ReadString());
                }
            }
        }

        public bool CheckBundle(string name) {
            return false;
        }

        public bool IsExist(string assetName) {
            return GetBundleName(assetName) != null;
        }

        public bool IsExistRawFile(string assetName) {
            if (rawAsset == null) return false;
            return rawAsset.ContainsKey(assetName);
        }

        public string GetRawAssetName(string assetName) {
            if (rawAsset != null && rawAsset.TryGetValue(assetName,out var name)) {
                return name;
            }
            return null;
        }
    }
}