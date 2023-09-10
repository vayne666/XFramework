using UnityEditor;
using UnityEngine;
namespace XFramework.Editor {

    public enum WarpBool {
        None = 0,
        True,
        False,
    }

    /// <summary>
    /// Name of the build target.
    ///The valid options for the name are 
    ///"Standalone", "Web", "iPhone", "Android", "WebGL",
    ///"Windows Store Apps", "PS4", "PSM", "XboxOne", "Nintendo 3DS" and "tvOS".
    /// </summary>
    public enum PlatformName {
        Standalone,
        Web,
        iPhone,
        Android,
        WebGL,
    }


    public abstract class ImportSetting : ScriptableObject {
        public virtual void OnImport(string path) {
            OnImport(GetImporter(path));
        }
        public virtual void OnImport(AssetImporter assetImporter) { }

        public virtual void OnPostprocessAsset() {

        }


        protected AssetImporter GetImporter(string path) {
            return AssetImporter.GetAtPath(path);
        }

        protected bool GetBoolValue(WarpBool warpBool) {
            return warpBool == WarpBool.True;
        }
    }

}