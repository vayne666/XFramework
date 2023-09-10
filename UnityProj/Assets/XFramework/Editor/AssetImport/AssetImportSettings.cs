using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Sirenix.OdinInspector;
using Sirenix.Utilities;

namespace XFramework.Editor {
    [GlobalConfig(EditorConst.EditorConfigPath + "Import/")]
    public class AssetImportSettings : Sirenix.Utilities.GlobalConfig<AssetImportSettings> {

        [LabelText("配置所在路径")]
        [FolderPath]
        [OnValueChanged("ConfigPathValueChange")]
        public string configPath;

        [InfoBox("资源导入时从上向下匹配,只匹配一个规则后退出")]
        [TableList(ShowIndexLabels = true)]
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
            EditorGUILayout.Space(10);
            using (new EditorGUILayout.HorizontalScope()) {
                EditorGUILayout.LabelField("创建规则：");
                if (GUILayout.Button("查看规则")) {
                    SelectConfigPath();
                }
            }
            EditorGUILayout.Space(10);
            using (new EditorGUILayout.VerticalScope()) {
                if (importSettings == null) return;
                foreach (var item in importSettings) {
                    if (GUILayout.Button(item.Name)) {
                        AssetUtil.CreateScriptObjectAndTypeName(item,AssetImportConst.AssetImportSettingsPath,true);
                        ConfigPathValueChange();
                    }
                }
            }

        }

        private void RefreshSettings() {
            AssetImportManager.RefreshSettings(configPath);
        }

        private void SelectConfigPath() {
            var obj = AssetDatabase.LoadAssetAtPath(configPath,typeof(DefaultAsset));
            if (obj != null) Selection.activeObject = obj;
        }
    }
    [Serializable]
    public class AssetImportSettingItem {

        //[LabelText("路径")]
        [FolderPath]
        public string path;

        //[LabelText("资源类型")]
        [OnValueChanged("AssetTypeValueChange")]
        public AssetType assetType;

        //[LabelText("使用规则")]
        [ValueDropdown("settingNames")]
        public string settingName;

        // [LabelText("导入时是否启用规则")]
        public bool isUseRule;

        private List<string> settingNames => AssetImportManager.GetSettingsByType(assetType);

        private void AssetTypeValueChange() {
            settingName = String.Empty;
        }

        [GUIColor(0,1,0)]
        [Button("执行此规则",ButtonSizes.Medium)]
        public void Execute() {
            if (EditorUtility.DisplayDialog("tips","执行此规则?","ok","cancel")) {
                AssetImportManager.FormatBySetting(this);
            }
        }
    }

}
