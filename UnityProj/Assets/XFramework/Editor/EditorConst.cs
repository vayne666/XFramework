using UnityEditor;
using UnityEngine;

namespace XFramework.Editor {
    public class EditorConst {
        public const string EditorMenuRoot = "XFramework/";

        public const string EditorConfigPath = "XFramework/EditorConfig/";

        /// <summary>
        ///App目录
        /// </summary>
        public const string BuildPath = "Build/";
        /// <summary>
        /// Bundle目录
        /// </summary>
        public const string BundlePath = "Bundle/";
        /// <summary>
        ///本次更新Bundle的临时目录，每次打包清空
        /// </summary>
        public const string BundleTempPath = "BundleTemp/";
        /// <summary>
        /// 版本文件，更新文件目录
        /// </summary>
        public const string UpdatepPath = "Update/";
        /// <summary>
        /// 本次更新文件目录，每次打包清空
        /// </summary>
        public const string UpdateTempPath = "UpdateTemp/";




        public const string SDKPath = "SDK/";

        public static string keystoreName => $"{PlayerSettings.productName}.keystore";

        public const string keystorePass = "keystorePass.txt";

        public const string keyaliasPass = "keyaliasPass.txt";

        public const string SdkConfigPath = "SDK/sdkConfig.json";

        public const string BundleInfoName = "bundleInfo{0}.txt";

        public const string BundleExt = ".bundle";

        public const string AppSourcePath = "Assets/XFramework/EditorConfig/AppSource.txt";

        public static string SdkDirectory {
            get {
#if UNITY_ANDROID
                return "Android\\SDK\\";
#elif UNITY_IPHONE
                return "iOS\\SDK\\";
#else
                return "Windows\\SDK\\";
#endif
            }
        }

        public static string ResourcePath {
            get {
                return Application.dataPath + "/Resources/";
            }
        }



    }

}