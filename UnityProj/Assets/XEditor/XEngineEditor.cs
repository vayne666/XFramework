using XFrame;
using UnityEditor;

namespace XEditor {
    [CustomEditor(typeof(XEngine))]
    public class XEngineEditor : Editor {
        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            EditorGUILayout.LabelField("Assets");
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Pool");
        }
    }
}