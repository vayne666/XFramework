using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using System.IO;
using UnityEditor;
using UnityEngine;
using XFramework;
using XHotfix;

public class GridWindow : OdinEditorWindow {

    [MenuItem("Sokoban/GridWindow")]
    public static void OpenWindows() {
        var windows = EditorWindow.GetWindow<GridWindow>();
    }

    public int mapLevel = 1;


    public SimpleVector3 originPoint;
    public SimpleVector3 gridSize;
    public SimpleVector3Int BornGrid;

    private static string PathFormat = "Res/Map/map{0}.bytes";

    [TableMatrix(HorizontalTitle = "Grids",RowHeight = 30)]
    public GridType[,] grids;

    protected override void OnEnable() {
        base.OnEnable();
        if (grids == null) {
            grids = new GridType[10,10];
            for (int i = 0; i < 10; i++) {
                for (int j = 0; j < 10; j++) {
                    grids[i,j] = GridType.Ground;
                }
            }
        }
    }


    [Button]
    public void Load() {
        var path = Path.Combine(Application.dataPath,string.Format(PathFormat,mapLevel));
        if (File.Exists(path)) {
            Map map = XJsonUtil.ToObject<Map>(File.ReadAllText(path));
            var row = map.grids.GetLength(0);
            var col = map.grids.GetLength(1);
            grids = new GridType[row,col];

            for (int i = 0; i < row; i++) {
                for (int j = 0; j < col; j++) {
                    grids[i,j] = map.GetGrid(i,j).gridType;
                }
            }
            originPoint = map.originPoint;
            gridSize = map.gridSize;
        } else {
            Debug.Log("关卡文件不存在");
        }

    }

    [Button]
    public void Save() {
        Debug.Log("Save");
        Map map = new();
        map.Level = mapLevel;
        map.originPoint = originPoint;
        map.gridSize = gridSize;
        var row = grids.GetLength(0);
        var col = grids.GetLength(1);
        XHotfix.Grid[,] mapGrids = new XHotfix.Grid[row,col];
        for (int i = 0; i < row; i++) {
            for (int j = 0; j < col; j++) {
                var grid = new XHotfix.Grid();
                grid.gridType = grids[i,j];
                mapGrids[i,j] = grid;
            }
        }
        map.grids = mapGrids;
        var json = XJsonUtil.ToJson(map);
        var path = Path.Combine(Application.dataPath,string.Format(PathFormat,mapLevel));
        Debug.Log($"Save File:{path}");
        XFileUtil.Save(path,json);
        AssetDatabase.Refresh();
    }

    [Button]
    public void Test() {
        Vector3 v1 = Vector3.down;
        var json = XJsonUtil.ToJson(v1);
        Debug.Log(json);
    }

    protected override void OnBeginDrawEditors() {
        base.OnBeginDrawEditors();
        //Sirenix.Utilities.t

    }
}