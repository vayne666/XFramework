using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using XFrame;

namespace XEditor {
    public class UIMenu {
        private const string MenuRoot = "GameObject/XUI/";

        [MenuItem(MenuRoot + "Empty", priority = 10)]
        public static void CreateEmpty() {
            var component = CreateNode<XEmpty>("empty");
            component.raycastTarget = true;
        }

        [MenuItem(MenuRoot + "Text", priority = 11)]
        public static void CreateText() {
            var component = CreateNode<XTextMesh>("text");
            SetTextDefaultValue(component);
        }

        [MenuItem(MenuRoot + "Image", priority = 12)]
        public static void CreateImage() {
            var component = CreateNode<XImage>("image");
            component.raycastTarget = false;
        }

        [MenuItem(MenuRoot + "RawImage", priority = 13)]
        public static void CreateRawImage() {
            var component = CreateNode<RawImage>("image");
            component.raycastTarget = false;
        }

        [MenuItem(MenuRoot + "Button", priority = 14)]
        public static void CreateButton() {
            var component = CreateNode<XImage>("button");
            var btn = component.gameObject.AddComponent<XButton>();
            btn.transition = Selectable.Transition.None;
            SetSizeDelta(component, 160, 30);
        }

        [MenuItem(MenuRoot + "ButtonAndText", priority = 15)]
        public static void CreateButtonAndText() {
            Undo.IncrementCurrentGroup();
            var component = CreateNode<XImage>("button");
            var btn = component.gameObject.AddComponent<XButton>();
            btn.transition = Selectable.Transition.None;
            SetSizeDelta(component, 160, 30);
            var txt = CreateNode<XTextMesh>("text", component.gameObject);
            var rect = txt.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            SetTextDefaultValue(txt);
        }

        [MenuItem(MenuRoot + "Slider", priority = 16)]
        public static void CreateSlider() { }


        [MenuItem(MenuRoot + "InputField",priority = 17)]
        public static void CreateInputField() {
            //Undo.IncrementCurrentGroup();
            //var c
        }



        public static T CreateNode<T>(string name, GameObject parent = null) where T : Component {
            GameObject go = new GameObject(name);
            if (parent != null || Selection.gameObjects.Length > 0) {
                parent = parent == null ? Selection.gameObjects[0] : parent;
                go.transform.SetParent(parent.transform, false);
                go.layer = parent.layer;
            }

            Undo.RegisterCreatedObjectUndo(go, "Create Image");
            Selection.activeObject = go;
            return go.AddComponent<T>();
        }

        public static void SetSizeDelta(Component component, float width, float height) {
            var rect = component.GetComponent<RectTransform>();
            if (rect != null) {
                rect.sizeDelta = new Vector2(width, height);
            }
        }

        private static void SetTextDefaultValue(XTextMesh text) {
            if (text != null) {
                text.alignment = TextAlignmentOptions.Center;
                text.fontSize = 22;
                text.color = Color.black;
                text.text = "text";
                text.raycastTarget = false;
            }
        }
    }
}