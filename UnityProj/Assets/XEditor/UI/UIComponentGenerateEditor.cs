using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using XFrame;

namespace XEditor {

    [CustomEditor(typeof(UIComponentGenerate))]
    public class UIComponentGenerateEditor : Editor {

        UIComponentGenerate generate;
        private void OnEnable() {
            generate = (UIComponentGenerate)target;
        }

        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            if (GUILayout.Button("Generate Code File")) {
                UIGenerateCode.GenerateCode(generate,true);
            }

            if (GUILayout.Button("Generate Code Copy")) {
                UIGenerateCode.GenerateCode(generate);
            }
        }
    }
}
