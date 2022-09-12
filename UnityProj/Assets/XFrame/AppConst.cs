using System.Collections;
using System.Collections.Generic;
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


        public static string CachePath = Application.persistentDataPath + "/";
        public static string StreamingAssetsPath = Application.streamingAssetsPath + "/";
    }
}