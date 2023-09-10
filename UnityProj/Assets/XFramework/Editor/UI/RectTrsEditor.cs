using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine;
using System.Reflection;
using System.Linq;
using XFramework;

namespace XFramework.Editor {

    [CustomEditor(typeof(RectTransform))]
    public class RectTrsEditor : UnityEditor.Editor {

        private UnityEditor.Editor rectIns;
        private MethodInfo onSceneGUI;
        private static readonly object[] emptyArray = new object[0];
        public RectTransform rectTransform;

        private void OnEnable() {
            var editorType = Assembly.GetAssembly(typeof(UnityEditor.Editor)).GetTypes().FirstOrDefault(m => m.Name == "RectTransformEditor");
            rectIns = CreateEditor(targets,editorType);
            onSceneGUI = editorType.GetMethod("OnSceneGUI",BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            rectTransform = target as RectTransform;
        }


        public override void OnInspectorGUI() {
            if (rectIns != null) {
                rectIns.OnInspectorGUI();
            }
            GUILayout.Space(10);
            if (GUILayout.Button("Mark UI")) {
                if (rectTransform != null) {
                    var comp = rectTransform.GetOrAddComponent<UIComponent>();
                    comp.CheckType();
                    //CheckType(comp);
                }
            }
        }

        private void OnSceneGUI() {
            if (rectIns) {
                onSceneGUI.Invoke(rectIns,emptyArray);
            }
        }
        private void OnDisable() {
            if (rectIns) {
                DestroyImmediate(rectIns);
            }
        }


        //public enum UIComponentType {
        //    Transform,
        //    GameObject,
        //    XText,
        //    XTextTmp,
        //    XButton,
        //    XImage,
        //    XRawImage,
        //    XToggle,
        //    XEmpty,
        //    XList,
        //    XInputField,
        //    XInputFieldTmp,

        //}

        private void CheckType(UIComponent component) {
            if (component == null) return;
            if (component.GetComponent<XText>() != null) {
                component.type = UIComponentType.XText;
            } else if (component.GetComponent<XTextTmp>() != null) {
                component.type = UIComponentType.XTextTmp;
            } else if (component.GetComponent<XButton>() != null) {
                component.type = UIComponentType.XButton;
            } else if (component.GetComponent<XImage>() != null) {
                component.type = UIComponentType.XImage;
            } else if (component.GetComponent<XRawImage>() != null) {
                component.type = UIComponentType.XRawImage;
            } else if (component.GetComponent<XToggle>() != null) {
                component.type = UIComponentType.XToggle;
            } else if (component.GetComponent<XEmpty>() != null) {
                component.type = UIComponentType.XEmpty;
            } else if (component.GetComponent<XList>() != null) {
                component.type = UIComponentType.XList;
            } else if (component.GetComponent<XInputField>() != null) {
                component.type = UIComponentType.XInputField;
            } else if (component.GetComponent<XInputFieldTmp>() != null) {
                component.type = UIComponentType.XInputFieldTmp;
            } else if (component.name.StartsWith("trs")) {
                component.type = UIComponentType.Transform;
            } else {
                component.type = UIComponentType.GameObject;
            }

        }
    }
}
