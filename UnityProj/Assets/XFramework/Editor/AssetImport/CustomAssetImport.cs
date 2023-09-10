using UnityEngine;
using UnityEditor;
namespace XFramework.Editor {
    public class CustomAssetImport : AssetPostprocessor {
        
        // void OnPreprocessAsset() {
        //
        // }

        public static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths) {
            foreach (string item in importedAssets) {
                if (AssetImportConst.IsSpriteAtlas(item)) {
                    OnPostprocessAtlas(item);
                }
            }
        }

        public void OnPreprocessTexture() {
            if (!assetImporter.importSettingsMissing) return;
            AssetImportManager.FormatAsset(assetImporter, AssetType.Texture);
        }

        //纹理导入之后
        // public void OnPostprocessTexture(Texture2D tex) {
        //     //Debug.Log("OnPostprocessTexture=" + tex.name);
        //     //TextureImporter textureImporter = (TextureImporter)assetImporter;
        // }

        private static void OnPostprocessAtlas(string path) {

            var importer = AssetImporter.GetAtPath(path);
            if (AssetImportConst.IsFirstImportByFlag(importer)) {
                AssetImportManager.FormatAsset(importer, AssetType.SpriteAtlas);
                importer.userData = AssetImportConst.FirstFlag;
            }
        }
        public void OnPreprocessAudio() {
            if (!assetImporter.importSettingsMissing) return;
            AssetImportManager.FormatAsset(assetImporter, AssetType.AudioClip);
        }

        //音频导入之后
        // public void OnPostprocessAudio(AudioClip clip) {
        //     //Debug.Log("OnPostprocessAudio=" + clip.name);
        // }

        ////--导入模型前
        //public void OnPreprocessModel() {
        //    //Debug.Log("导入模型前 OnPreprocessModel");
        //    //ModelImporter modelImporter = (ModelImporter)assetImporter;
        //}

        //模型导入之后调用
        // public void OnPostprocessModel(GameObject go) {
        //     //Debug.Log("OnPostprocessModel=" + go.name);
        // }




    }


}