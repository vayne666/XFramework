using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace XEditor {
    public enum AssetType {
        Def,
        Texture,
        Atlas,
        Audio,
        Model,
    }

    public class AssetImportManager {
        static readonly Dictionary<AssetType, List<string>> Type2Settings = new Dictionary<AssetType, List<string>>();
        static readonly Dictionary<string, ImportSetting> Name2Setting = new Dictionary<string, ImportSetting>();

        [InitializeOnLoadMethod]
        private static void Init() {
            RefreshSettings(AssetImportSettings.Instance.configPath);
        }

        public static void FormatAsset(string path, AssetType assetType) {
            FormatAsset(AssetImporter.GetAtPath(path), assetType);
        }
        public static void FormatAsset(AssetImporter importer, AssetType assetType) {
            if (importer == null) return;
            AssetImportSettings assetImportSettings = AssetImportSettings.Instance;
            foreach (var item in assetImportSettings.assetImportSettingItems) {
                if (item.assetType == assetType && importer.assetPath.StartsWith(item.path)) {
                    Format(item.settingName, importer);
                }
            }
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
                        AddSetting(AssetType.Atlas, setting);
                        break;
                    case AudioSetting:
                        AddSetting(AssetType.Audio, setting);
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
    }
}