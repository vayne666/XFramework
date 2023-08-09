using System.IO;
using UnityEngine;

namespace XFrame {
    public class ResUtil {

        public static AssetBundle CreateBundle(string name) {
            var path = GetBundlePath(name);
            XLog.Info($"CreateBundle:{path}");
            return AssetBundle.LoadFromFile(path);
        }

        public static AsyncRequest CreateBundleAsync(string name) {
            var path = GetBundlePath(name);
            XLog.Info($"CreateBundleAsync:{path}");
            var request = new LocalBundleRequest();
            request.request = AssetBundle.LoadFromFileAsync(path);
            return request;
        }


        public static string GetBundlePath(string name) {
            var path = AppConst.CachePath + name;
            if (File.Exists(path)) {
                return path;
            } else {
                if (AppSourceConfig.Ins.IsExists(name)) {
                    return AppConst.StreamingAssetsPath + name;
                }
            }
            return string.Empty;
        }


        public static UnityEngine.Object LoadAsset(Bundle bundle,string assetNmae) {
            if (bundle == null) return null;
            if (string.IsNullOrEmpty(assetNmae)) return null;
            var name = (AppConst.ResRootPath + assetNmae);
            XLog.Info($"LoadAsset:Bundle:{bundle.Id} Name: {name}");
            return bundle.LoadAsset(name);
        }

        public static AssetBundleRequest LoadAssetAsync(Bundle bundle,string assetNmae) {
            if (bundle == null) return null;
            if (string.IsNullOrEmpty(assetNmae)) return null;
            var name = (AppConst.ResRootPath + assetNmae);
            XLog.Info($"LoadAssetAsync:Bundle:{bundle.Id} Name: {name}");
            return bundle.LoadAssetAsync(name);
        }


        public static byte[] LoadRawAsset(string name) {
            var path = name;
            if (File.Exists(path)) {
                return File.ReadAllBytes(path);
            } else {
                if (AppSourceConfig.Ins.IsExists(name)) {
                    // read to streamingAssetsPath
                }
            }

            return null;
        }




    }
}
