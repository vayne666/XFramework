using UnityEditor;
using XFramework;

namespace XFramework.Editor {
    [CustomEditor(typeof(XButton))]
    public class XButtonEditor : UnityEditor.UI.ButtonEditor {
        private SerializedProperty isScale;
        private SerializedProperty targetScale;
        private SerializedProperty clickInterval;

        protected override void OnEnable() {
            base.OnEnable();
            isScale = serializedObject.FindProperty("isScale");
            targetScale = serializedObject.FindProperty("targetScale");
            clickInterval = serializedObject.FindProperty("clickInterval");
        }

        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            EditorGUILayout.Space(5);
            EditorGUILayout.PropertyField(isScale);
            EditorGUI.indentLevel++;
            if (isScale.boolValue) {
                EditorGUILayout.PropertyField(targetScale);
            }
            EditorGUI.indentLevel--;
            EditorGUILayout.PropertyField(clickInterval);
            serializedObject.ApplyModifiedProperties();
        }
    }
}