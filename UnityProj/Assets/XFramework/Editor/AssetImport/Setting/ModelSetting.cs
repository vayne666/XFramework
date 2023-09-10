using UnityEditor;
namespace XFramework.Editor {
    public class ModelSetting : ImportSetting {

       
        public override void OnImport(AssetImporter assetImporter) {
            ModelImporter modelImporter = (ModelImporter)assetImporter;
            if (modelImporter == null) return;
        }
    }

}