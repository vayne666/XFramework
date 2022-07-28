using XFrame;
using UnityEditor;
using UnityEditor.UI;

namespace XEditor {
    [CustomEditor(typeof(XRawImage))]
    public class XRawImageEditor : RawImageEditor {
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