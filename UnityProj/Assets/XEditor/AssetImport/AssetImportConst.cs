using System.IO;
using UnityEditor;
namespace XEditor {
    public static class AssetImportConst {
        public const string Android = "Android";
        public const string IPhone = "iPhone";
        public const string Standalone = "Standalone";

        public const string FirstFlag = "F";
        public const string AtlasExt = ".spriteatlasv2";
        public const string AssetImportSettingsPath = "Assets/EditorConfig/Import/";
        public static bool IsChinese(string str) {
            foreach (var item in str) {
                if ((int)item > 127) {
                    return true;
                }
            }
            return false;
        }

        public static bool IsSpriteAtlas(string assetPath) {
            if (Path.GetExtension(assetPath).Equals(AtlasExt)) {
                return true;
            }
            return false;
        }


        public static bool IsFirstImportByFlag(AssetImporter importer) {
            if (importer != null) {
                return string.IsNullOrEmpty(importer.userData);
            }
            return false;
        }


    }

}