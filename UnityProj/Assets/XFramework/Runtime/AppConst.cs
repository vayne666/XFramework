using System.IO;
using UnityEngine;

namespace XFramework {

    /// <summary>
    /// 更新模式
    /// </summary>
    public enum UpdateMode {
        None = 0,   //单机不更新
        Init = 1,   //初始化的时候下载所有资源
        Play = 2    //游戏中使用时有更新则下载
    }

    public enum HotfixMode {
        None,
        Hybird,
    }


    public class AppConst {
        public const string ResRootPath = "Assets/Res/";
        public const string BundleExt = ".bundle";
        public const string JsonExt = ".json";
        public const string AssetsRoot = "Assets/Res";
        public const string VersionName = "version.txt";
        public const string PatchData = "patchData.bytes";
        public const string Manifest = "manifest.bytes";
        public const string BuildTime = "buildTime.txt";
        public const string AppSource = "appsouce.txt";

        public const string DllPath = "Code/XHotfix.dll.bytes";
        public const string PdbPath = "Code/XHotfix.pdb.bytes";

        public const string TmpSettingPath = "Font/TMP Settings.asset";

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
                    cachePath = XFileUtil.UnityProjParentPath + "/cache/";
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

        private static string resourcesPath = string.Empty;

        public static string ResourcesPath {
            get {
                if (string.IsNullOrEmpty(resourcesPath)) resourcesPath = Application.dataPath + "/Resources/";
                return resourcesPath;
            }
        }

        public static string CombineCachePath(string path) => Path.Combine(CachePath,path);
        public static string CombineResourcesPath(string path) => Path.Combine(ResourcesPath,path);
        public static string CombineStreamingAssetsPath(string path) => Path.Combine(StreamingAssetsPath,path);

    }
}