using UnityEngine;
using UnityEditor;
using XFrame;
namespace XEditor {

    [CustomEditor(typeof(XButton))]
    public class XButtonEditor : UnityEditor.UI.ButtonEditor {
        private XButton xButton;
        protected override void OnEnable() {
            base.OnEnable();
            xButton = (XButton)target;
        }

        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            EditorGUILayout.Space(5);
            xButton.isScale = EditorGUILayout.Toggle("IsScaleAnim", xButton.isScale);
            EditorGUI.indentLevel++;
            if (xButton.isScale) {
                xButton.targetScale = EditorGUILayout.Vector3Field("AnimScale", xButton.targetScale);
            }
            EditorGUI.indentLevel--;
            xButton.clickInterval = EditorGUILayout.FloatField("Click Interval", xButton.clickInterval);
            EditorGUI.indentLevel--;
            if (GUI.changed) {
                EditorUtility.SetDirty(target);
            }
        }
    }
}