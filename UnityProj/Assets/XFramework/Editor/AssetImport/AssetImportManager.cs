using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace XFramework.Editor {
    public enum AssetType {
        DefaultAsset,
        Texture,
        SpriteAtlas,
        AudioClip,
        Model,
        Material,
        VideoClip,
        Font,
    }

    public class AssetImportManager {
        static readonly Dictionary<AssetType, List<string>> Type2Settings = new Dictionary<AssetType, List<string>>();
        static readonly Dictionary<string, ImportSetting> Name2Setting = new Dictionary<string, ImportSetting>();

        static readonly Dictionary<AssetType, string> typeNames = new Dictionary<AssetType, string>() {
            //{AssetType.SpriteAtlas,"Texture" }
        };


        [InitializeOnLoadMethod]
        private static void Init() {
            RefreshSettings(AssetImportSettings.Instance.configPath);
        }

        public static void FormatAsset(string path, AssetType assetType) {
            FormatAsset(AssetImporter.GetAtPath(path), assetType);
        }


        /// <summary>
        /// 只匹配第一个符合的规则
        /// </summary>
        /// <param name="importer"></param>
        /// <param name="assetType"></param>
        public static void FormatAsset(AssetImporter importer, AssetType assetType) {
            if (importer == null) return;
            AssetImportSettings assetImportSettings = AssetImportSettings.Instance;
            foreach (var item in assetImportSettings.assetImportSettingItems) {
                var path = item.path + "/";
                if (item.assetType == assetType && item.isUseRule && importer.assetPath.StartsWith(path)) {
                    Format(item.settingName, importer);
                    break;
                }
            }
        }


        public static void FormatBySetting(AssetImportSettingItem setting) {
            var typeName = typeNames.ContainsKey(setting.assetType)
                ? typeNames[setting.assetType] : setting.assetType.ToString();
            //Debug.Log($"type name:{typeName}");
            var assets = AssetDatabase.FindAssets($"t:{typeName}", new string[] { setting.path });
            if (assets == null || assets.Length < 1) return;
            var max = assets.Length;
            if (max > 200) {
                if (!EditorUtility.DisplayDialog("tips", $"format total:{max}", "ok", "cancel")) {
                    return;
                }
            }
            var format = GetSettingsByName(setting.settingName);
            if (format == null) return;

            for (int i = 0; i < max; i++) {
                var path = AssetDatabase.GUIDToAssetPath(assets[i]);
                if (EditorUtility.DisplayCancelableProgressBar("format", path, i / max)) {
                    break;
                }
                format.OnImport(path);
            }
            EditorUtility.ClearProgressBar();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void Format(string settingName, AssetImporter importer) {
            if (Name2Setting.TryGetValue(settingName, out var setting)) {
                setting.OnImport(importer);
            }

        }

        public static void RefreshSettings(string settingPath) {
            if (string.IsNullOrEmpty(settingPath)) return;
            //settings.Clear();
            Type2Settings.Clear();
            Name2Setting.Clear();
            var assets = AssetDatabase.FindAssets("t:Object", new string[] { settingPath });
            foreach (var asset in assets) {
                var path = AssetDatabase.GUIDToAssetPath(asset);
                var obj = AssetDatabase.LoadAssetAtPath(path, typeof(ImportSetting));
                if (obj == null) continue;
                var setting = obj as ImportSetting;
                //settings.Add(obj.name);
                Name2Setting.Add(obj.name, obj as ImportSetting);
                switch (obj) {
                    case TextureSetting:
                    AddSetting(AssetType.Texture, setting);
                    break;
                    case AtlasSetting:
                    AddSetting(AssetType.SpriteAtlas, setting);
                    break;
                    case AudioSetting:
                    AddSetting(AssetType.AudioClip, setting);
                    break;
                }
            }
        }

        private static void AddSetting(AssetType assetType, ImportSetting setting) {
            if (!Type2Settings.TryGetValue(assetType, out var names)) {
                names = new List<string> { setting.name };
                Type2Settings.Add(assetType, names);
            } else {
                names.Add(setting.name);
            }
            names.Sort();
        }

        public static List<string> GetSettingsByType(AssetType assetType) {
            Type2Settings.TryGetValue(assetType, out var names);
            return names;
        }

        private static ImportSetting GetSettingsByName(string name) {
            Name2Setting.TryGetValue(name, out var setting);
            return setting;

        }
    }
}
