using UnityEditor;
using XFrame;

namespace XEditor {
    [CustomEditor(typeof(XButton))]
    public class XButtonEditor : UnityEditor.UI.ButtonEditor {
        private SerializedProperty isExport;
        private SerializedProperty isScale;
        private SerializedProperty targetScale;
        private SerializedProperty clickInterval;

        protected override void OnEnable() {
            base.OnEnable();
            isExport = serializedObject.FindProperty("isExport");
            isScale = serializedObject.FindProperty("isScale");
            targetScale = serializedObject.FindProperty("targetScale");
            clickInterval = serializedObject.FindProperty("clickInterval");
        }

        // public override void OnInspectorGUI() {
        //     base.OnInspectorGUI();
        //     EditorGUILayout.Space(5);
        //     xButton.isScale = EditorGUILayout.Toggle("IsScaleAnim", xButton.isScale);
        //     EditorGUI.indentLevel++;
        //     if (xButton.isScale) {
        //         xButton.targetScale = EditorGUILayout.Vector3Field("AnimScale", xButton.targetScale);
        //     }
        //     EditorGUI.indentLevel--;
        //     xButton.clickInterval = EditorGUILayout.FloatField("Click Interval", xButton.clickInterval);
        //     EditorGUI.indentLevel--;
        //     if (GUI.changed) {
        //         EditorUtility.SetDirty(target);
        //     }
        // }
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
            EditorGUI.indentLevel--;
            EditorGUILayout.PropertyField(isExport);
            serializedObject.ApplyModifiedProperties();
        }
    }
}