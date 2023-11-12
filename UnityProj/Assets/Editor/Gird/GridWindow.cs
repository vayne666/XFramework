using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using XHotfix;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using UnityEngine.UIElements;
using System;
using System.Text;
using XFramework;
using System.IO;

public class GridWindow : OdinEditorWindow {

    private static string PathFormat = "Res/Map/map{0}.bytes";
    static Color bg = new Color(169f / 255f,169f / 255f,169f / 255f,0.5f);
    static Color red = new Color(1,0,0);
    static Color box = new Color(218 / 255f,165f / 255f,32f / 255f);
    static Color player = new Color(0,128f / 255f,0);
    static Color target = new Color(1,105f / 255f,180f / 255f);


    [HorizontalGroup("Level")]
    public int mapLevel = 1;

    public SimpleVector3 originPoint;
    public SimpleVector3 gridSize;





    [TableMatrix(HorizontalTitle = "Grids",DrawElementMethod = "DrawColoredEnumElement",ResizableColumns = false,RowHeight = 50)]
    public XHotfix.Grid[,] grids = null;
    GridType gridType = GridType.Ground;
    private static XHotfix.Grid current;

    [MenuItem("Sokoban/GridWindow")]
    static void Open() {
        EditorWindow.GetWindow<GridWindow>(true);
        GUIStyle uIStyle = new GUIStyle();

    }

    protected override void OnEnable() {
        if (grids == null) {
            CreateNew();
        }
    }

    [HorizontalGroup("Level")]
    [Button("Load",ButtonSizes.Medium)]
    public void Load() {
        var path = Path.Combine(Application.dataPath,string.Format(PathFormat,mapLevel));
        if (File.Exists(path)) {
            Map map = XJsonUtil.ToObject<Map>(File.ReadAllText(path));
            var row = map.grids.GetLength(0);
            var col = map.grids.GetLength(1);
            grids = new XHotfix.Grid[row,col];
            for (int i = 0; i < row; i++) {
                for (int j = 0; j < col; j++) {
                    grids[i,j] = map.GetGrid(i,j);
                }
            }
            originPoint = map.originPoint;
            gridSize = map.gridSize;
        } else {
            Debug.Log("关卡文件不存在");
        }
    }


    [HorizontalGroup("Btn")]
    [Button("CreateNew",ButtonSizes.Large)]
    public void CreateNew() {
        grids = new XHotfix.Grid[10,10];
        for (int i = 0; i < 10; i++) {
            for (int j = 0; j < 10; j++) {
                grids[i,j] = new XHotfix.Grid();
                grids[i,j].gridType = GridType.Ground;
            }
        }
    }


    [HorizontalGroup("Btn")]
    [Button("Save",ButtonSizes.Large)]
    public void Save() {
        Map map = new();
        map.Level = mapLevel;
        map.originPoint = originPoint;
        map.gridSize = gridSize;
        var row = grids.GetLength(0);
        var col = grids.GetLength(1);
        int bornCount = 0;
        int targetCount = 0;
        int boxCount = 0;
        XHotfix.Grid[,] mapGrids = new XHotfix.Grid[row,col];
        for (int i = 0; i < row; i++) {
            for (int j = 0; j < col; j++) {
                var grid = new XHotfix.Grid();
                grid.gridType = grids[i,j].gridType;
                mapGrids[i,j] = grid;
                if (grids[i,j].IsBox)
                    boxCount++;
                if (grids[i,j].IsTargetPoint)
                    targetCount++;
                if (grid.IsPlayer)
                    bornCount++;
            }
        }
        if (bornCount != 1) {
            Debug.Log($"出生点数量错误");
            return;
        }

        if (targetCount != boxCount) {
            Debug.Log($"箱子和目标个数不一样,b:{boxCount},t:{targetCount}");
            return;
        }
        map.grids = mapGrids;
        var json = XJsonUtil.ToJson(map);
        var path = Path.Combine(Application.dataPath,string.Format(PathFormat,mapLevel));
        Debug.Log($"Save File:{path}");
        XFileUtil.Save(path,json);
        AssetDatabase.Refresh();
    }






    private static XHotfix.Grid DrawColoredEnumElement(Rect rect,XHotfix.Grid value) {
        if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition) && Event.current.button == 0) {
            CreateGenericMenu(value.gridType);
            current = value;
        }
        Color color = bg;
        if (value.IsObstacle || value.IsDestructive)
            color = red;
        if (value.IsBox)
            color = box;
        if (value.IsTargetPoint)
            color = target;
        if (value.IsPlayer)
            color = player;

        UnityEditor.EditorGUI.DrawRect(rect.Padding(1),color);
        GUI.Label(rect.Padding(4),GridTypeToStr(value.gridType));

        return value;
    }

    public static void CreateGenericMenu(GridType gridType) {
        GenericMenu menu = new GenericMenu();
        //menu.AddItem(new GUIContent(nameof(GridType.Ground)),(gridType | GridType.Ground) > 0,MenuClick,GridType.Ground);
        menu.AddItem(new GUIContent(nameof(GridType.Obstacle)),(gridType & GridType.Obstacle) != 0,MenuClick,GridType.Obstacle);
        menu.AddItem(new GUIContent(nameof(GridType.Destructive)),(gridType & GridType.Destructive) > 0,MenuClick,GridType.Destructive);
        menu.AddItem(new GUIContent(nameof(GridType.Box)),(gridType & GridType.Box) != 0,MenuClick,GridType.Box);
        menu.AddItem(new GUIContent(nameof(GridType.TargetPoint)),(gridType & GridType.TargetPoint) != 0,MenuClick,GridType.TargetPoint);
        menu.AddItem(new GUIContent(nameof(GridType.BornPoint)),(gridType & GridType.BornPoint) != 0,MenuClick,GridType.BornPoint);
        menu.ShowAsContext();

        //Ground = 0,
        //Obstacle = 1 << 1,
        //Destructive = 1 << 2,
        //Box = 1 << 3,
        //TargetPoint = 1 << 4,
        //BornPoint = 1 << 5,
    }



    private static void MenuClick(object userData) {
        var gridType = (GridType)userData;
        if (current != null) {
            if ((gridType & current.gridType) != 0) {
                current.gridType ^= gridType;
            } else {
                current.gridType |= gridType;
            }
        }
        GUI.changed = true;
        //Event.current.Use();
    }

    private static string GridTypeToStr(GridType gridType) {
        string str = "G";
        if ((gridType & GridType.Obstacle) != 0) {
            str += ",O";
        }

        if ((gridType & GridType.Destructive) != 0) {
            str += ",D";
        }
        if ((gridType & GridType.Box) != 0) {
            str += ",B";
        }
        if ((gridType & GridType.TargetPoint) != 0) {
            str += ",T";
        }
        if ((gridType & GridType.BornPoint) != 0) {
            str += ",P";
        }

        return str;
    }
}