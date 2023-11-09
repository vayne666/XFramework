//using Sirenix.OdinInspector;
//using Sirenix.OdinInspector.Editor;
//using Sirenix.Utilities;
//using System.Collections.Generic;
//using System.IO;
//using UnityEditor;
//using UnityEngine;
//using XFramework;

//public class EditGridTest : OdinEditorWindow {
//    [MenuItem("Sokoban/Grid")]
//    public static void OpenWindows() {
//        var windows = EditorWindow.GetWindow<EditGridTest>();
//        //windows.minSize = new Vector2(1200,900);
//    }

//    //public int row;
//    //public int col;

//    //int[,] datas;
//    private static SokobanGridEditorItem curItem = null;

//    [TableMatrix(HorizontalTitle = "Grids",DrawElementMethod = "DrawColoredEnumElement",RowHeight = 30)]
//    public SokobanGridEditorItem[,] grids;

//    private static GenericMenu _menu;

//    private static Dictionary<GridType,Color> colors = new Dictionary<GridType,Color>() {
//        {GridType.Floor, new Color(0,0,0,0.5f) },
//        {GridType.Obstacle, new Color(1, 0f, 0f) },
//        {GridType.Destructive, new Color(1, 1, 0) },
//        {GridType.BornPoint, new Color(0f, 1f, 0f) },
//    };

//    protected override void OnEnable() {
//        base.OnEnable();
//        if (grids == null) {
//            grids = new SokobanGridEditorItem[10,10];
//            for (int i = 0; i < 10; i++) {
//                for (int j = 0; j < 10; j++) {
//                    grids[i,j] = new SokobanGridEditorItem();
//                }
//            }
//        }
//        if (_menu == null) {
//            _menu = new GenericMenu();
//            _menu.AddItem(new GUIContent("Floor"),false,ChangeType,GridType.Floor);
//            _menu.AddItem(new GUIContent("Obstacle"),false,ChangeType,GridType.Obstacle);
//            _menu.AddItem(new GUIContent("Destructive"),false,ChangeType,GridType.Destructive);
//            _menu.AddItem(new GUIContent("BornPoint"),false,ChangeType,GridType.BornPoint);
//        }
//        curItem = null;
//    }

//    private static SokobanGridEditorItem DrawColoredEnumElement(Rect rect,SokobanGridEditorItem value) {
//        //if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition)) {
//        //    value = !value;
//        //    GUI.changed = true;
//        //    Event.current.Use();
//        //}
//        //if (value == null) return null;

//        if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && rect.Contains(Event.current.mousePosition)) {
//            //value = !value;
//            //GUI.changed = true;
//            //Event.current.Use();
//            curItem = value;
//            _menu.ShowAsContext();
//        }
//        if (value != null) {
//            var color = colors[value.gridType];
//            UnityEditor.EditorGUI.DrawRect(rect.Padding(1),color);
//        }
//        return value;
//    }

//    protected override void DrawEditors() {
//        //EditorGUILayout.BeginHorizontal();

//        //GUILayout.Box("Floor");
//        //GUI.backgroundColor = Color.red;

//        //GUILayout.Space(2);
//        //GUILayout.Label("Obstacle");
//        //GUILayout.Box(EditorGUIUtility.whiteTexture);
//        //GUI.backgroundColor = Color.red;
//        //GUILayout.Space(2);
//        //GUILayout.Label("Destructive");
//        //GUILayout.Box(EditorGUIUtility.whiteTexture);
//        //GUI.backgroundColor = Color.yellow;
//        //GUILayout.Space(2);
//        //GUILayout.Label("BornPoint");
//        //GUILayout.Box(EditorGUIUtility.whiteTexture);
//        //GUI.backgroundColor = Color.green;
//        //GUILayout.Space(2);
//        //EditorGUILayout.EndHorizontal();
//        base.DrawEditors();

//        //GUILayout.Space(10);
//        //if (GUILayout.Button("Save")) {
//        //    var json = JsonUtil.ToJson(grids);
//        //    Debug.Log(json);
//        //}
//    }

//    private void ChangeType(object userdata) {
//        if (curItem != null) {
//            GridType type = (GridType)userdata;
//            curItem.gridType = type;
//            GUI.changed = true;
//            //Event.current.Use();
//        }
//    }

//    [Button]
//    public void Save() {
//        var json = JsonUtil.ToJson(grids);
//        Debug.Log(json);
//        var path = Path.Combine(Application.dataPath,$"Res//Map//map1.json");
//        Debug.Log($"Save {path}");
//        XFramework.FileUtil.Save(json,path);
//        AssetDatabase.Refresh();
//    }

//    //private void OnGUI() {
//    //    EditorGUILayout.Space(4);
//    //    GUILayout.BeginHorizontal();
//    //    row = EditorGUILayout.IntField("行",row);
//    //    EditorGUILayout.Space(4);
//    //    col = EditorGUILayout.IntField("列",col);
//    //    if (GUILayout.Button("生成")) {
//    //    }
//    //    EditorGUILayout.EndHorizontal();

//    //    for (int i = 0; i < row; i++) {
//    //        GUILayout.BeginHorizontal();
//    //        for (int j = 0; j < col; j++) {
//    //            if (GUILayout.Button("QAQ")) {
//    //                Debug.Log("qaq");
//    //            }
//    //        }
//    //        EditorGUILayout.EndHorizontal();
//    //    }
//    //}
//}

//public class SokobanGridEditor : SerializedMonoBehaviour {
//}

//public enum GridType {
//    Floor = 0,
//    Obstacle = 1,
//    Destructive = 2,
//    BornPoint = 3,
//}

//[System.Serializable]
//public class SokobanGridEditorItem {
//    public GridType gridType = GridType.Floor;
//}