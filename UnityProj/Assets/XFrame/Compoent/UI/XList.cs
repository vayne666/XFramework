using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {
    public enum ListLayout {
        SingleHorizontal,
        SingleVertical,
        Horizontal,
        Vertical,
    }

    public enum Direction {
        Left,
        Right,
        Top,
        Bottom,
    }


    public class XList : MonoBehaviour {
        public GameObject item;
        public Vector2 space;
        public int row;
        public int column;
        public ListLayout layout;

        private List<GameObject> objs;

        private Vector3 startPos;
        public Action<int, GameObject> onRefreshItem;

        private int realRow, realColumn;
        private void Awake() {
            if (!Check()) return;
            item.transform.localScale = Vector3.zero;
            objs = new List<GameObject>();
            startPos = item.transform.localPosition;
        }

        public void Build(int count) {
            if (!Check()) return;
            CreateObj(count);
            realRow = layout == ListLayout.Horizontal ? row : Mathf.CeilToInt((float)count / column);
            realColumn = layout == ListLayout.Horizontal ? Mathf.CeilToInt((float)count / row) : column;
            //Debug.Log($"real row:{realRow}  col:{realColumn}");
            for (var i = 0; i < count; i++) {
                GameObject obj = objs[i];
                float posX = 0;
                float posY = 0;
                switch (layout) {
                    case ListLayout.SingleHorizontal:
                        posX = startPos.x + i * space.x;
                        posY = startPos.y;
                        break;
                    case ListLayout.SingleVertical:
                        posX = startPos.x;
                        posY = startPos.y + i * space.y;
                        break;
                    case ListLayout.Horizontal:
                    case ListLayout.Vertical:
                        //行固定，自动列
                        var curRow = i / realColumn;
                        var curCl = i % realColumn;
                        posX = layout == ListLayout.Horizontal ? startPos.x + curCl * space.x : startPos.y + curCl * space.y;
                        posY = layout == ListLayout.Horizontal ? startPos.y + curRow * space.y : startPos.x + curRow * space.x;
                        break;
                }
#if UNITY_EDITOR
                obj.name = i.ToString();
#endif
                obj.transform.localScale = Vector3.one;
                obj.transform.localPosition = new Vector3(posX, posY, 0);
            }
            if (objs.Count > count) {
                for (int i = count; i < objs.Count; i++) {
                    var obj = objs[i];
                    obj.transform.localScale = Vector3.zero;
                }
            }
        }

        private void CreateObj(int count) {
            if (count > objs.Count) {
                int start = objs.Count;
                for (int i = start; i < count; i++) {
                    objs.Add(GameObject.Instantiate(item, transform));
                }
            }

        }

        private bool Check() {
            if (item != null) return true;
            XLog.LogError("list param error");
            return false;
        }

#if UNITY_EDITOR
        [ContextMenu("Test")]
        private void Test() {
            if (Application.isPlaying) Build(50);
        }
#endif

#if UNITY_EDITOR
        [ContextMenu("Test1")]
        private void Test1() {
            if (Application.isPlaying) Build(20);
        }
#endif

    }
}