using UnityEditor;
using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections;

namespace XFramework.Editor {
    public class TextureSetting : ImportSetting {


        public bool isNeedImporterType;
        [ShowIf("isNeedImporterType")]
        public TextureImporterType importerType;

        public WarpBool isMinMap;
        public WarpBool isReadable;

        public bool isNeedNpotScale;
        [ShowIf("isNeedNpotScale")]
        public TextureImporterNPOTScale npotScale;

        public bool isNeedWrapMode;
        [ShowIf("isNeedWrapMode")]
        public TextureWrapMode wrapMode = TextureWrapMode.Clamp;

        public bool isNeedFilterMode;
        [ShowIf("isNeedFilterMode")]
        public FilterMode filterMode = FilterMode.Bilinear;

        //[TabGroup("Android")]
        [TabGroup(nameof(PlatformName.Android))]
        [HideLabel]
        public TexturePlatformSetting android;
        [TabGroup(nameof(PlatformName.iPhone))]
        [HideLabel]
        public TexturePlatformSetting iPhone;
        [TabGroup(nameof(PlatformName.Standalone))]
        [HideLabel]
        public TexturePlatformSetting standalone;

        [TabGroup(nameof(PlatformName.WebGL))]
        [HideLabel]
        public TexturePlatformSetting webGL;

      

        public override void OnImport(AssetImporter assetImporter) {
            if (assetImporter == null) return;
            TextureImporter importer = assetImporter as TextureImporter;
            if (importer == null) return;
            if (isNeedImporterType) importer.textureType = importerType;
            if (isMinMap != WarpBool.None) importer.mipmapEnabled = GetBoolValue(isMinMap);
            if (isReadable != WarpBool.None) importer.isReadable = GetBoolValue(isReadable);
            importer.alphaIsTransparency = importer.DoesSourceTextureHaveAlpha();
            if (isNeedWrapMode) importer.wrapMode = wrapMode;
            if (isNeedFilterMode) importer.filterMode = filterMode;
            if (isNeedNpotScale) importer.npotScale = npotScale;
            SetPlatformTextureSetting(importer, nameof(PlatformName.Standalone), standalone);
            SetPlatformTextureSetting(importer, nameof(PlatformName.Android), android);
            SetPlatformTextureSetting(importer, nameof(PlatformName.iPhone), iPhone);
            SetPlatformTextureSetting(importer, nameof(PlatformName.WebGL), webGL);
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
            TextureImporterPlatformSettings importSetting = importer.GetPlatformTextureSettings(name);
            importSetting.overridden = setting.overridden;
            if (importSetting.overridden) {
                importSetting.format = setting.format;
                importSetting.maxTextureSize = setting.maxTextureSize;
                importSetting.name = name;
            }
            importer.SetPlatformTextureSettings(importSetting);
        }

    }

    [System.Serializable]
    public class TexturePlatformSetting {

        [LabelText("是否启用")]
        public bool overridden = false;

        [LabelText("压缩方式")]
        public TextureImporterFormat format = TextureImporterFormat.ASTC_6x6;

        [LabelText("最大尺寸")]
        [ValueDropdown("textureSizes")]
        public int maxTextureSize = 2048;

        private static IEnumerable textureSizes = new ValueDropdownList<int>()
        {
            256,512,1024,2048,4096,
        };
    }
}