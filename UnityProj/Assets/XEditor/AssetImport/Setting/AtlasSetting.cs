using System.Collections;
using System.IO;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;

namespace XEditor {
    public class AtlasSetting : ImportSetting {



        [TitleGroup("Packing")]
        public WarpBool isIncludeInBuild = WarpBool.True;
        public WarpBool allowRotation = WarpBool.True;
        public WarpBool tightPacking;

        [ValueDropdown("paddings")]
        public int padding = 4;

        [TitleGroup("Texture")]
        public WarpBool isReadable;
        public WarpBool isMipmap;
        public WarpBool isSrgp = WarpBool.True;
        public bool isNeedFilterMode;
        [ShowIf("isNeedFilterMode")]
        public FilterMode filterMode = FilterMode.Bilinear;

        [TitleGroup("Sprite")]
        [InfoBox("如果存在父目录,则创建时自动关联目录下和图集同名的 文件夹(没有则创建)")]
        [LabelText("散图父目录")]
        [FolderPath]
        public string rootPath;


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



        private static IEnumerable paddings = new ValueDropdownList<int>(){
       2,4,8,
    };

      
#if UNITY_2021_3_3
        public override void OnImport(AssetImporter assetImporter) {
            if (assetImporter == null) return;
            SpriteAtlasAsset spriteAtlasAsset = SpriteAtlasAsset.Load(assetImporter.assetPath);
            if (isIncludeInBuild != WarpBool.None) {
                spriteAtlasAsset.SetIncludeInBuild(GetBoolValue(isIncludeInBuild));
            }
            SpriteAtlasPackingSettings settings = spriteAtlasAsset.GetPackingSettings();
            if (allowRotation != WarpBool.None) settings.enableRotation = GetBoolValue(allowRotation);
            if (tightPacking != WarpBool.None) settings.enableTightPacking = GetBoolValue(tightPacking);
            settings.padding = padding;
            spriteAtlasAsset.SetPackingSettings(settings);
            SetPlatformSetting(spriteAtlasAsset, nameof(PlatformName.Standalone), standalone);
            SetPlatformSetting(spriteAtlasAsset, nameof(PlatformName.Android), android);
            SetPlatformSetting(spriteAtlasAsset, nameof(PlatformName.iPhone), iPhone);
            SetPlatformSetting(spriteAtlasAsset, nameof(PlatformName.WebGL), webGL);
            var textureSetting = spriteAtlasAsset.GetTextureSettings();
            if (isReadable != WarpBool.None) textureSetting.readable = GetBoolValue(isReadable);
            if (isMipmap != WarpBool.None) textureSetting.generateMipMaps = GetBoolValue(isMipmap);
            if (isNeedFilterMode) textureSetting.filterMode = filterMode;
            spriteAtlasAsset.SetTextureSettings(textureSetting);
            var obj = GetOrCreateSpritePath(Path.GetFileNameWithoutExtension(assetImporter.assetPath));
            if (obj != null) {
                spriteAtlasAsset.Add(new Object[] { obj });
            }
            SpriteAtlasAsset.Save(spriteAtlasAsset, assetImporter.assetPath);
        }

        private void SetPlatformSetting(SpriteAtlasAsset atlasAsset, string platform, TexturePlatformSetting setting) {
            TextureImporterPlatformSettings importSetting = atlasAsset.GetPlatformSettings(platform);
            importSetting.overridden = setting.overridden;
            if (setting.overridden) {
                importSetting.format = setting.format;
                importSetting.maxTextureSize = setting.maxTextureSize;
                importSetting.name = platform;
            }
            atlasAsset.SetPlatformSettings(importSetting);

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

        private UnityEngine.Object GetOrCreateSpritePath(string name) {
            if (string.IsNullOrEmpty(rootPath)) return null;
            var obj = AssetDatabase.LoadAssetAtPath(rootPath + "/" + name, typeof(DefaultAsset));
            if (obj == null) {
                var path = AssetDatabase.CreateFolder(rootPath, name);
                obj = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(path), typeof(DefaultAsset));
            }
            return obj;
        }
    }
}