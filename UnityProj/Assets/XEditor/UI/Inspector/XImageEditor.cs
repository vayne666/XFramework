using UnityEditor;
using UnityEditor.UI;
using UnityEngine;
using XFrame;

namespace XEditor {
    [CustomEditor(typeof(XImage))]
    public class XImageEditor : ImageEditor {
        private SerializedProperty isExport;
        protected override void OnEnable() {
            base.OnEnable();
            isExport = serializedObject.FindProperty("isExport");
        }

        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            EditorGUILayout.PropertyField(isExport);
            serializedObject.ApplyModifiedProperties();
        }
    }
}