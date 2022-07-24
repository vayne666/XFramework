using UnityEditor;
using UnityEngine;
namespace XEditor {
    public abstract class ImportSetting : ScriptableObject {
        public virtual void OnImport(string path) { }
        public virtual void OnImport(AssetImporter assetImporter) { }

        public virtual void OnPostprocessAsset() {

        }


        protected AssetImporter GetImporter(string path) {
            return AssetImporter.GetAtPath(path);
        }
    }

}