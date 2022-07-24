using System.Collections;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.Serialization;

namespace XEditor {
    public class AtlasSetting : ImportSetting {
        public bool isIncludeInBuild = true;
        public bool allowRotation = true;
        public bool tightPacking;
        [ValueDropdown("paddings")]
        public int padding = 4;

        [TabGroup("Android")]
        [HideLabel]
        public TexturePlatformSetting android;
        [TabGroup("IOS")]
        [HideLabel]
        public TexturePlatformSetting ios;
        [TabGroup("Windows")]
        [HideLabel]
        public TexturePlatformSetting windows;


        private static IEnumerable paddings = new ValueDropdownList<int>(){
       2,4,8,
    };

        public override void OnImport(string path) {
            OnImport(GetImporter(path));
        }
#if UNITY_2021_3_3
        public override void OnImport(AssetImporter assetImporter) {
            if (assetImporter == null) return;
            SpriteAtlasAsset spriteAtlasAsset = SpriteAtlasAsset.Load(assetImporter.assetPath);
            spriteAtlasAsset.SetIncludeInBuild(isIncludeInBuild);
            SpriteAtlasPackingSettings settings = new SpriteAtlasPackingSettings();
            settings.enableRotation = allowRotation;
            settings.enableTightPacking = tightPacking;
            settings.padding = padding;
            spriteAtlasAsset.SetPackingSettings(settings);
            SetPlatformSetting(spriteAtlasAsset, AssetImportConst.Standalone, windows);
            SetPlatformSetting(spriteAtlasAsset, AssetImportConst.Android, android);
            SetPlatformSetting(spriteAtlasAsset, AssetImportConst.IPhone, ios);
            SpriteAtlasAsset.Save(spriteAtlasAsset, assetImporter.assetPath);
        }

        private void SetPlatformSetting(SpriteAtlasAsset atlasAsset, string platform, TexturePlatformSetting setting) {
            TextureImporterPlatformSettings importSetting = new TextureImporterPlatformSettings();
            importSetting.overridden = setting.overridden;
            if (setting.overridden) {
                importSetting.format = setting.format;
                importSetting.maxTextureSize = setting.maxTextureSize;
                importSetting.name = platform;
                atlasAsset.SetPlatformSettings(importSetting);
            }

        }

#endif


#if UNITY_2022_1_OR_NEWER
    public override void OnImport(AssetImporter assetImporter) {
        if (assetImporter == null) return;
        SpriteAtlasImporter importer = assetImporter as SpriteAtlasImporter;
        if (importer == null) return;
        importer.includeInBuild = includeInBuild;
        SpriteAtlasPackingSettings spriteAtlasPacking = new SpriteAtlasPackingSettings();
        spriteAtlasPacking.padding = padding;
        spriteAtlasPacking.enableRotation = allowRotation;
        spriteAtlasPacking.enableTightPacking = tigthPacking;
        spriteAtlasPacking.padding = padding;
        importer.packingSettings = spriteAtlasPacking;

        SetPlatformTextureSetting(importer, "Standalone", winFormat, maxSize);
        SetPlatformTextureSetting(importer, "Android", andFormat, maxSize);
        SetPlatformTextureSetting(importer, "iPhone", iosFormat, maxSize);
    }
    private static void SetPlatformTextureSetting(SpriteAtlasImporter importer, string platform, TextureImporterFormat format, int size) {
        TextureImporterPlatformSettings settings = new TextureImporterPlatformSettings();
        settings.overridden = true;
        settings.format = format;
        settings.maxTextureSize = size;
        settings.name = platform;
        importer.SetPlatformSettings(settings);
    }
#endif
    }
}