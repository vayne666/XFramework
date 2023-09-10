using XFramework;
using UnityEditor;
using UnityEngine;

namespace XFramework.Editor {
    [CustomEditor(typeof(XEngine))]
    public class XEngineEditor : UnityEditor.Editor {
        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            EditorGUILayout.LabelField("Assets");
            if (GUILayout.Button("保存当前资源到首包")) {
                SaveAsset();
            }
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Pool");
        }


        private void SaveAsset() {
            var assets = XEngine.ResLoader.GetUseAssets();
            foreach (var asset in assets) {
                Debug.Log(asset);

            }
        }
    }
}