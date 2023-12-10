using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace XFramework.Editor {

    public enum UISceneMenuOpt {
        CreateText,
        CreateXTextLegacy,
        CreateImage,
        CreateRawImage,
        CreateButton,
        CreateButtonAnText,
        CreateButtonAnTextTmp,
        CreateToggle,
        CreateToggleGroup,
        CreateInputField,
        CreateInputFieldTmp,
        CreateSlider,
        CreateDropDown,
        CreateEmpty,
        SiblingAdd,
        SiblingReduce,
        SiblingFirst,
        SiblingLast,
        Merge,
        LayoutTop,
        LayoutDown,
        LayoutLeft,
        LayoutRight,
    }

    public class UISceneMenu {
        private static GenericMenu _menu;

        [InitializeOnLoadMethod]
        private static void Init() {
            _menu = new GenericMenu();
            _menu.AddItem(new GUIContent("Create/Text"),false,MenuClick,UISceneMenuOpt.CreateText);
            _menu.AddItem(new GUIContent("Create/Image"),false,MenuClick,UISceneMenuOpt.CreateImage);
            _menu.AddItem(new GUIContent("Create/RawImage"),false,MenuClick,UISceneMenuOpt.CreateRawImage);
            _menu.AddItem(new GUIContent("Create/Button"),false,MenuClick,UISceneMenuOpt.CreateButton);
            _menu.AddItem(new GUIContent("Create/ButtonText"),false,MenuClick,UISceneMenuOpt.CreateButtonAnText);
            _menu.AddItem(new GUIContent("Create/ButtonTextTmp"),false,MenuClick,UISceneMenuOpt.CreateButtonAnTextTmp);
            _menu.AddItem(new GUIContent("Create/Toggle"),false,MenuClick,UISceneMenuOpt.CreateToggle);
            _menu.AddItem(new GUIContent("Create/ToggleGroup"),false,MenuClick,UISceneMenuOpt.CreateToggleGroup);
            _menu.AddItem(new GUIContent("Create/InputField"),false,MenuClick,UISceneMenuOpt.CreateInputField);
            _menu.AddItem(new GUIContent("Create/InputFieldTmp"),false,MenuClick,UISceneMenuOpt.CreateInputFieldTmp);
            _menu.AddItem(new GUIContent("Create/DropDown"),false,MenuClick,UISceneMenuOpt.CreateDropDown);
            _menu.AddItem(new GUIContent("Create/Slider"),false,MenuClick,UISceneMenuOpt.CreateSlider);
            _menu.AddItem(new GUIContent("Create/Empty"),false,MenuClick,UISceneMenuOpt.CreateEmpty);
            _menu.AddItem(new GUIContent("Create/XTextLegacy"),false,MenuClick,UISceneMenuOpt.CreateXTextLegacy);

            _menu.AddItem(new GUIContent("Sibling/+1"),false,MenuClick,UISceneMenuOpt.SiblingAdd);
            _menu.AddItem(new GUIContent("Sibling/-1"),false,MenuClick,UISceneMenuOpt.SiblingReduce);
            _menu.AddItem(new GUIContent("Sibling/First"),false,MenuClick,UISceneMenuOpt.SiblingFirst);
            _menu.AddItem(new GUIContent("Sibling/Last"),false,MenuClick,UISceneMenuOpt.SiblingLast);

            _menu.AddItem(new GUIContent("Layout/Top"),false,MenuClick,UISceneMenuOpt.LayoutTop);
            _menu.AddItem(new GUIContent("Layout/Down"),false,MenuClick,UISceneMenuOpt.LayoutDown);
            _menu.AddItem(new GUIContent("Layout/Left"),false,MenuClick,UISceneMenuOpt.LayoutLeft);
            _menu.AddItem(new GUIContent("Layout/Right"),false,MenuClick,UISceneMenuOpt.LayoutRight);
            _menu.AddItem(new GUIContent("Merge"),false,MenuClick,UISceneMenuOpt.Merge);

            SceneView.duringSceneGui -= OnSceneGUI;
            SceneView.duringSceneGui += OnSceneGUI;
        }

        private static void OnSceneGUI(SceneView view) {
            if (Event.current.type == EventType.MouseDown && Event.current.button == 1) {
                if (Selection.objects.Length < 1) return;
                var obj = Selection.objects[0] as GameObject;
                if (obj != null && obj.GetComponent<RectTransform>() != null) {
                    _menu.ShowAsContext();
                }
            }
        }

        private static void MenuClick(object userdata) {
            UISceneMenuOpt opt = (UISceneMenuOpt)userdata;
            switch (opt) {
                case UISceneMenuOpt.CreateText:
                    UIMenu.CreateText();
                    break;

                case UISceneMenuOpt.CreateXTextLegacy:
                    UIMenu.CreateXTextLegacy();
                    break;

                case UISceneMenuOpt.CreateImage:
                    UIMenu.CreateImage();
                    break;

                case UISceneMenuOpt.CreateRawImage:
                    UIMenu.CreateRawImage();
                    break;

                case UISceneMenuOpt.CreateButton:
                    UIMenu.CreateButton();
                    break;

                case UISceneMenuOpt.CreateButtonAnText:
                    UIMenu.CreateButtonAndText();
                    break;

                case UISceneMenuOpt.CreateButtonAnTextTmp:
                    UIMenu.CreateButtonAndTextTmp();
                    break;

                case UISceneMenuOpt.CreateToggle:
                    UIMenu.CreateToggle();
                    break;

                case UISceneMenuOpt.CreateToggleGroup:
                    //UIMenu.CreateButtonAndText();
                    break;

                case UISceneMenuOpt.CreateInputField:
                    UIMenu.CreateInputField();
                    break;

                case UISceneMenuOpt.CreateInputFieldTmp:
                    UIMenu.CreateInputFieldTmp();
                    break;

                case UISceneMenuOpt.CreateDropDown:
                    //UIMenu.CreateButtonAndText();
                    break;
                case UISceneMenuOpt.CreateSlider:
                    UIMenu.CreateSlider();
                    break;

                case UISceneMenuOpt.CreateEmpty:
                    UIMenu.CreateEmpty();
                    break;

                case UISceneMenuOpt.SiblingAdd:
                    SetSelectSibling(1);
                    break;

                case UISceneMenuOpt.SiblingReduce:
                    SetSelectSibling(-1);
                    break;

                case UISceneMenuOpt.SiblingFirst:
                    SetSelectSiblingFirst();
                    break;

                case UISceneMenuOpt.SiblingLast:
                    SetSelectSibling(0,true);
                    break;

                case UISceneMenuOpt.Merge:
                    MergeSelect();
                    break;

                case UISceneMenuOpt.LayoutTop:
                case UISceneMenuOpt.LayoutDown:
                case UISceneMenuOpt.LayoutLeft:
                case UISceneMenuOpt.LayoutRight:
                    Alignment(opt);
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private static void SetSelectSibling(int offset,bool iSLast = false) {
            if (Selection.objects.Length > 0) {
                var obj = Selection.objects[0] as GameObject;
                if (obj != null) {
                    if (iSLast) {
                        obj.transform.SetAsLastSibling();
                    } else {
                        var cur = obj.transform.GetSiblingIndex();
                        obj.transform.SetSiblingIndex(cur + offset);
                    }
                }
            }
        }

        private static void SetSelectSiblingFirst() {
            var obj = GetSelectObj();
            if (obj == null) return;
            GameObject go = obj as GameObject;
            go.transform.SetAsFirstSibling();
        }

        private static void MergeSelect() {
            if (Selection.objects.Length > 0) {
                var objs = Selection.objects;
                var first = objs[0] as GameObject;
                if (first == null) return;
                Undo.IncrementCurrentGroup();
                GameObject obj = new GameObject("objs");
                var parent = first.transform.parent;
                obj.transform.SetParent(parent);
                obj.layer = parent.gameObject.layer;
                obj.AddComponent<RectTransform>();
                obj.transform.localPosition = Vector3.zero;
                Undo.RegisterCreatedObjectUndo(obj,"Merge Go");
                foreach (var item in objs) {
                    var go = item as GameObject;
                    if (go != null) Undo.SetTransformParent(go.transform,obj.transform,"Merge Trs");
                }
            }
        }

        private static void Alignment(UISceneMenuOpt opt) {
            if (Selection.objects.Length < 2) {
                return;
            }

            var objs = Selection.objects;
            float value = 0;
            bool isX = false;
            switch (opt) {
                case UISceneMenuOpt.LayoutTop:
                    var q = objs.Select(t => { return ((GameObject)t).transform.localPosition.y; });
                    value = q.Max();
                    break;

                case UISceneMenuOpt.LayoutDown:
                    var t1 = objs.Select(t => { return ((GameObject)t).transform.localPosition.y; });
                    value = t1.Min();
                    break;

                case UISceneMenuOpt.LayoutLeft:
                    var t2 = objs.Select(t => { return ((GameObject)t).transform.localPosition.x; });
                    value = t2.Min();
                    isX = true;
                    break;

                case UISceneMenuOpt.LayoutRight:
                    isX = true;
                    var t3 = objs.Select(t => { return ((GameObject)t).transform.localPosition.x; });
                    value = t3.Max();
                    break;
            }

            foreach (var item in objs) {
                var go = item as GameObject;
                if (go == null) continue;
                var pos = go.transform.localPosition;
                if (isX)
                    pos.x = value;
                else
                    pos.y = value;
                Undo.RecordObject(go.transform,"Trs");
                go.transform.localPosition = pos;
            }
        }

        private static UnityEngine.Object GetSelectObj() {
            if (Selection.objects.Length > 0) {
                return Selection.objects[0];
            }

            return null;
        }
    }
}