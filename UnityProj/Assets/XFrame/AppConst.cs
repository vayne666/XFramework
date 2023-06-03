using UnityEngine;

namespace XFrame {
    public class AppConst {
        public const string BundleExt = ".bundle";
        public const string JsonExt = ".json";
        public const string AssetsRoot = "Assets/Res";
        public const string VersionName = "version.bin";
        public const string PatchData = "patchData.bin";
        public const string Manifest = "manifest.bin";
        public const string BuildTime = "buildTime.bin";

        public const string DllPath = "Code/XHotfix.dll.bytes";
        public const string PdbPath = "Code/XHotfix.pdb.bytes";

#if UNITY_EDITOR
        public const string CofigMenuPath = "XFrame/Config/";
#endif

        private static string cachePath = string.Empty;
        public static string CachePath {
            get {
                if (string.IsNullOrEmpty(cachePath)) {
#if UNITY_ANDROID || UNITY_IPHONE
                    cachePath = Application.persistentDataPath + "/";
#elif UNITY_EDITOR
                    cachePath = FileUtil.UnityProjParentPath +"/cache/";
#else
                    cachePath= System.Environment.CurrentDirectory +"/cache/";
#endif
                }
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