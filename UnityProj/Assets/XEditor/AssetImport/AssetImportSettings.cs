using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Sirenix.OdinInspector;
using Sirenix.Utilities;

namespace XEditor {
    //[CreateAssetMenu(fileName = "AssetImportSettings", menuName = "Vayne/Import/AssetImportSettings", order = 0)]
    [GlobalConfig(AssetImportConst.AssetImportSettingsPath)]
    public class AssetImportSettings : GlobalConfig<AssetImportSettings> {

        [FolderPath]
        [OnValueChanged("ConfigPathValueChange")]
        public string configPath;

        public List<AssetImportSettingItem> assetImportSettingItems;

        private void OnValidate() {
            RefreshSettings();
        }

        private void ConfigPathValueChange() {
            RefreshSettings();
        }


        private List<Type> importSettings;

        [OnInspectorInit]
        void OnInspectorInit() {
            RefreshSettings();
            importSettings = new List<Type>();
            var types = typeof(ImportSetting).Assembly.GetTypes();
            foreach (var item in types) {
                var baseType = item.BaseType;
                if (baseType == null) continue;
                if (baseType.Name == "ImportSetting") {
                    importSettings.Add(item);
                }
            }
        }


        [OnInspectorGUI]
        private void OnInspectorGUI() {
            using (new EditorGUILayout.VerticalScope()) {
                EditorGUILayout.LabelField("Create Setting");
                if (importSettings == null) return;
                foreach (var item in importSettings) {
                    if (GUILayout.Button(item.Name)) {
                        AssetUtil.CreateScriptObjectAndTypeName(item, AssetImportConst.AssetImportSettingsPath, true);
                        ConfigPathValueChange();
                    }
                }
            }

        }

        private void RefreshSettings() {
            AssetImportManager.RefreshSettings(configPath);
        }
    }
    [Serializable]
    public class AssetImportSettingItem {
        [FolderPath]
        public string path;
        [OnValueChanged("AssetTypeValueChange")]
        public AssetType assetType;
        [ValueDropdown("settingNames")]
        public string settingName;

        private List<string> settingNames => AssetImportManager.GetSettingsByType(assetType);

        private void AssetTypeValueChange() {
            settingName = String.Empty;
        }
    }

}