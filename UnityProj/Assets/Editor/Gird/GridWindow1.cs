using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
public class GridWindow1 : EditorWindow {

    public int col = 6;
    public int row = 10;

    Vector2 size = new Vector2(30,30);
    Color backgroundColor = new Color(0f,100f / 255,0f);
    [MenuItem("Sokoban/GridWindow1111")]
    static void Open() {
        EditorWindow.GetWindow<GridWindow1>(true);
        GUIStyle uIStyle = new GUIStyle();

    }

    private void OnGUI() {

        //GUI.backgroundColor = Color.black;
        EditorGUILayout.BeginScrollView(Vector2.zero,GUILayout.Width(600),GUILayout.Height(600));

        //GUI.backgroundColor = Color.green;
        //GUILayout.BeginArea(new Rect(0,0,size.x,size.y));


        GUILayout.Label($"{col}-{row}");



        //GUILayout.EndArea();


        for (int i = 0; i < col; i++) {
            EditorGUILayout.BeginHorizontal();

            for (int j = 0; j < row; j++) {
                //GUILayout.Box("1111");
                DrawGrid(i,j);
            }


            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }


    private void DrawGrid(int col,int row) {

        GUILayout.BeginArea(new Rect(col * size.x,col * size.y,size.x,size.y));
        //EditorGUI.DrawRect(new Rect(col * size.x,col * size.y,size.x,size.y),Color.green);
        GUILayout.Label($"{col}-{row}");

        GUILayout.EndArea();
    }

}


