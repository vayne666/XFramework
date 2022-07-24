using UnityEditor;
using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections;

namespace XEditor {
    public class TextureSetting : ImportSetting {

        public bool isSrpite;
        public bool isMinMap;
        public bool isReadable;
        public TextureWrapMode wrapMode = TextureWrapMode.Clamp;
        public FilterMode filterMode = FilterMode.Bilinear;

        [TabGroup("Android")]
        [HideLabel]
        public TexturePlatformSetting android;
        [TabGroup("IOS")]
        [HideLabel]
        public TexturePlatformSetting ios;
        [TabGroup("Windows")]
        [HideLabel]
        public TexturePlatformSetting windows;

        public override void OnImport(string path) {
            OnImport(GetImporter(path));
        }

        public override void OnImport(AssetImporter assetImporter) {
            if (assetImporter == null) return;
            TextureImporter importer = assetImporter as TextureImporter;
            if (importer == null) return;
            if (isSrpite) {
                importer.textureType = TextureImporterType.Sprite;
            }
            importer.mipmapEnabled = isMinMap;
            importer.isReadable = isReadable;
            importer.alphaIsTransparency = importer.DoesSourceTextureHaveAlpha();
            importer.wrapMode = wrapMode;
            importer.filterMode = filterMode;
            SetPlatformTextureSetting(importer, AssetImportConst.Standalone, windows);
            SetPlatformTextureSetting(importer, AssetImportConst.Android, android);
            SetPlatformTextureSetting(importer, AssetImportConst.IPhone, ios);
        }


        private static void SetPlatformTextureSetting(TextureImporter importer, string platform, TextureImporterFormat format, int size) {
            TextureImporterPlatformSettings settings = new TextureImporterPlatformSettings();
            settings.overridden = true;
            settings.format = format;
            settings.maxTextureSize = size;
            settings.name = platform;
            importer.SetPlatformTextureSettings(settings);
        }

        private static void SetPlatformTextureSetting(TextureImporter importer, string name, TexturePlatformSetting setting) {
            TextureImporterPlatformSettings importSetting = new TextureImporterPlatformSettings();
            importSetting.overridden = setting.overridden;
            if (importSetting.overridden) {
                importSetting.format = setting.format;
                importSetting.maxTextureSize = setting.maxTextureSize;
                importSetting.name = name;
                importer.SetPlatformTextureSettings(importSetting);
            }
        }

    }

    [System.Serializable]
    public class TexturePlatformSetting {

        public bool overridden = false;
        public TextureImporterFormat format = TextureImporterFormat.ASTC_6x6;
        [ValueDropdown("textureSizes")]
        public int maxTextureSize = 2048;

        private static IEnumerable textureSizes = new ValueDropdownList<int>()
        {
            256,512,1024,2048,4096,
        };
    }
}