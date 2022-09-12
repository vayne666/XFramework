using System;
using System.IO;
using UnityEngine;

namespace XFrame {
    internal class BundleCreator {

        public static AssetBundle CreateBundle(string name) {
            return AssetBundle.LoadFromFile(GetBundlePath(name));
        }

        public static AssetBundleCreateRequest CreateBundleAsync(string name) {
            return AssetBundle.LoadFromFileAsync(GetBundlePath(name));
        }

        private static string GetBundlePath(string name) {
            var path = AppConst.CachePath + name;
            if (!File.Exists(path)) {
                path = AppConst.StreamingAssetsPath + name;
            }
            return path;
        }
    }
}
