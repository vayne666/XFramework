using UnityEngine;

namespace XFrame {
    public class AppConst {
        public const string BundleExt = ".bundle";
        public const string AssetsRoot = "Assets/Res";
        public const string VersionName = "version.txt";
        public const string PatchData = "patchData.bin";
        public const string Manifest = "manifest.bin";

        public const string DllPath = "Code/XHotfix.dll.bytes";
        public const string PdbPath = "Code/XHotfix.pdb.bytes";


        private static string cachePath = string.Empty;
        public static string CachePath {
            get {
                if (string.IsNullOrEmpty(cachePath)) cachePath = Application.persistentDataPath + "/";
                return cachePath;
            }
        }

        private static string streamingAssetsPath = string.Empty;
        public static string StreamingAssetsPath {
            get {
                if (string.IsNullOrEmpty(streamingAssetsPath)) streamingAssetsPath = Application.streamingAssetsPath + "/";
                return streamingAssetsPath;
            }
        }
    }
}