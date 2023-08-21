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

            if (GUILayout.Button("Generate Panel Script")) {
                UIGenerateCode.CreatePanelScript(generate);
            }

            GUILayout.BeginHorizontal();

            if (GUILayout.Button("Generate Comp Copy")) {
                UIGenerateCode.GenerateCode(generate);
            }

            if (GUILayout.Button("Generate Comp File")) {
                UIGenerateCode.GenerateCode(generate,true);
            }


            GUILayout.EndHorizontal();
        }
    }
}
