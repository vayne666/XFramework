using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using XFramework;

namespace XFramework.Editor {
    public class UIMenu {
        private const string MenuRoot = "GameObject/XUI/";


        public const int FontSize = 24;
        public static Color FontColor = Color.black;



        [MenuItem(MenuRoot + "Empty",priority = 10)]
        public static void CreateEmpty() {
            CreateIns(nameof(XEmpty));
            //var component = CreateNode<XEmpty>("empty");
            //component.raycastTarget = true;
        }

        [MenuItem(MenuRoot + "Text",priority = 11)]
        public static void CreateText() {
            //var component = CreateNode<XText>("text");
            //SetTextDefaultValue(component);
            CreateIns(nameof(XText));
        }

        [MenuItem(MenuRoot + "TextTmp",priority = 12)]
        public static void CreateTextMp() {
            //var component = CreateNode<XTextTmp>("text");
            //SetTextDefaultValue(component);
            CreateIns(nameof(XTextTmp));
        }


        [MenuItem(MenuRoot + "Image",priority = 13)]
        public static void CreateImage() {
            //var component = CreateNode<XImage>("image");
            //component.raycastTarget = false;
            CreateIns(nameof(XImage));
        }

        [MenuItem(MenuRoot + "RawImage",priority = 14)]
        public static void CreateRawImage() {
            //var component = CreateNode<RawImage>("image");
            //component.raycastTarget = false;
            CreateIns("XRawImage");
        }

        [MenuItem(MenuRoot + "Button",priority = 15)]
        public static void CreateButton() {
            //var component = CreateNode<XImage>("button");
            //var btn = component.gameObject.AddComponent<XButton>();
            //btn.transition = Selectable.Transition.None;
            //SetSizeDelta(component,160,30);
            //AddUIComponent(component);

            CreateIns("XButton");
        }

        [MenuItem(MenuRoot + "ButtonAndText",priority = 16)]
        public static void CreateButtonAndText() {
            CreateIns("XButtonAndText");
            //Undo.IncrementCurrentGroup();
            //var component = CreateNode<XImage>("button");
            //var btn = component.gameObject.AddComponent<XButton>();
            //btn.transition = Selectable.Transition.None;
            //SetSizeDelta(component,160,30);
            //var txt = CreateNode<XTextTmp>("text",component.gameObject);
            //var rect = txt.GetComponent<RectTransform>();
            //rect.anchorMin = Vector2.zero;
            //rect.anchorMax = Vector2.one;
            //rect.offsetMin = Vector2.zero;
            //rect.offsetMax = Vector2.zero;
            //SetTextDefaultValue(txt);
            //AddUIComponent(component);
        }

        [MenuItem(MenuRoot + "ButtonAndTextTmp",priority = 16)]
        public static void CreateButtonAndTextTmp() {
            CreateIns("XButtonAndTextTmp");
            //Undo.IncrementCurrentGroup();
            //var component = CreateNode<XImage>("button");
            //var btn = component.gameObject.AddComponent<XButton>();
            //btn.transition = Selectable.Transition.None;
            //SetSizeDelta(component,160,30);
            //var txt = CreateNode<XTextTmp>("text",component.gameObject);
            //var rect = txt.GetComponent<RectTransform>();
            //rect.anchorMin = Vector2.zero;
            //rect.anchorMax = Vector2.one;
            //rect.offsetMin = Vector2.zero;
            //rect.offsetMax = Vector2.zero;
            //SetTextDefaultValue(txt);
            //AddUIComponent(component);
        }

        [MenuItem(MenuRoot + "Slider",priority = 17)]
        public static void CreateSlider() {
            CreateIns("XSlider");
        }


        [MenuItem(MenuRoot + "InputField",priority = 18)]
        public static void CreateInputField() {
            CreateIns(nameof(XInputField));
        }

        [MenuItem(MenuRoot + "InputFieldTmp",priority = 18)]
        public static void CreateInputFieldTmp() {
            CreateIns(nameof(XInputFieldTmp));
        }



        public static T CreateNode<T>(string name,GameObject parent = null) where T : Component {
            GameObject go = new GameObject(name);
            if (parent != null || Selection.gameObjects.Length > 0) {
                parent = parent == null ? Selection.gameObjects[0] : parent;
                go.transform.SetParent(parent.transform,false);
                go.layer = parent.layer;
            }

            Undo.RegisterCreatedObjectUndo(go,"Create Image");
            Selection.activeObject = go;
            return go.AddComponent<T>();
        }

        public static void SetSizeDelta(Component component,float width,float height) {
            var rect = component.GetComponent<RectTransform>();
            if (rect != null) {
                rect.sizeDelta = new Vector2(width,height);
            }
        }


        private static void SetTextDefaultValue(XText text) {
            if (text != null) {
                text.alignment = TextAnchor.MiddleCenter;
                text.fontSize = FontSize;
                text.color = FontColor;
                text.text = "text";
                text.raycastTarget = false;
            }
        }

        private static void SetTextDefaultValue(XTextTmp text) {
            if (text != null) {
                text.alignment = TextAlignmentOptions.Center;
                text.fontSize = FontSize;
                text.color = FontColor;
                text.text = "text";
                text.raycastTarget = false;
            }
        }

        private static void AddUIComponent(Component component) {
            if (component != null) {
                var comp = component.gameObject.AddComponent<UIComponent>();
                comp.CheckType();
            }
        }


        [MenuItem(MenuRoot + "CreatePanel",priority = -10)]
        public static void CreatePanel() {
            var component = CreateNode<RectTransform>("Panel");
            //var rect = component.GetComponent<RectTransform>();
            component.anchorMin = Vector2.zero;
            component.anchorMax = Vector2.one;
            component.offsetMin = Vector2.zero;
            component.offsetMax = Vector2.zero;
            component.GetOrAddComponent<UIComponentGenerate>();
            //UIGenerateCode.CreatePanel("Dialog","DialogPanel","Assets/XHotfix/Logic/Dialog/View");
            //UIGenerateCode.CreatePanel("Dialog","DialogPanel","D:\\SelfProj\\XFramework\\UnityProj\\Assets\\XHotfix\\Logic\\Dialog\\View");
        }


        private static void CreateIns(string name,GameObject parent = null) {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/XFramework/EditorResources/UI/{name}.prefab");
            if (prefab != null) {
                var go = GameObject.Instantiate(prefab);
                go.name = name;
                //PrefabUtility.UnpackPrefabInstance(go,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
                if (parent != null || Selection.gameObjects.Length > 0) {
                    parent = parent == null ? Selection.gameObjects[0] : parent;
                    go.transform.SetParent(parent.transform,false);
                    go.layer = parent.layer;
                }
                Undo.RegisterCreatedObjectUndo(go,"CreateGo");
                Selection.activeObject = go;
            }

        }
    }
}