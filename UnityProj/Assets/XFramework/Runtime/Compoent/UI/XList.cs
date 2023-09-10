using System;
using System.Collections.Generic;
using System.Security.Policy;
using UnityEngine;

namespace XFramework {
    public enum ListLayout {
        Horizontal,
        Vertical,
    }

    public enum Direction {
        Left,
        Right,
        Top,
        Bottom,
    }

    public enum EnableType {
        Active,
        Pos,
        Scale,
    }


    [RequireComponent(typeof(RectTransform))]
    public class XList : MonoBehaviour {
        [HideInInspector]
        public static Vector3 hidePos = new(20000,20000,20000);
        public RectTransform item;
        public Vector2 size;
        public Vector2 space;
        [Header("水平代表固定行,垂直代表固定列")]
        public int row;
        public ListLayout layout;
        public EnableType enableType;
        public bool isReSize;
        [HideInInspector]
        public Action<int,GameObject> onRefreshItem;
        private List<RectTransform> objs;
        private int realRow, realColumn;
        private RectTransform rectTransform;
        private void Awake() {
            if (!Check()) return;
            rectTransform = GetComponent<RectTransform>();
            InitItem();
            objs = new List<RectTransform>();
        }

        public void Build(int count) {
            BuildInternal(count);
        }

        public void Build(int row,int count) {
            this.row = row;
            BuildInternal(count);
        }

        public void Build(int row,ListLayout layout,int count) {
            this.row = row;
            this.layout = layout;
            BuildInternal(count);
        }


        private void BuildInternal(int count) {
            if (!Check()) return;
            realRow = layout == ListLayout.Horizontal ? row : Mathf.CeilToInt((float)count / row);
            realColumn = layout == ListLayout.Horizontal ? Mathf.CeilToInt((float)count / row) : row;
            //Debug.Log($"real row:{realRow}  col:{realColumn}");
            if (isReSize) ReSize();
            CreateObj(count);
            for (int i = 0; i < count; i++) {
                var curRow = i / realColumn;
                var curCl = i % realColumn;
                //Debug.Log($"row:{curRow}, col:{curCl}");
                var posX = curCl * (size.x + space.x);
                var posY = curRow * (size.y + space.y);
                var rect = objs[i];
                EnableItem(rect,true);
                rect.transform.localScale = Vector3.one;
                rect.anchoredPosition = new Vector2(posX,-posY);
#if UNITY_EDITOR
                rect.name = i.ToString();
#endif
                onRefreshItem?.Invoke(i,rect.gameObject);
            }
            if (objs.Count > count) {
                int start = objs.Count;
                for (int i = count; i < objs.Count; i++) {
                    EnableItem(objs[i],false);
                }
            }
        }

        public GameObject GetItemByIndex(int index) {
            if (index < 0 || index >= objs.Count) return null;
            return objs[index].gameObject;
        }

        private void InitItem() {
            item.anchorMax = Vector2.up;
            item.anchorMin = Vector2.up;
            item.pivot = Vector2.up;
            item.anchoredPosition = Vector2.zero;
            if (size == Vector2.zero) {
                size = item.sizeDelta;
            }
            EnableItem(item,false);
        }

        private void CreateObj(int count) {
            if (count > objs.Count) {
                int start = objs.Count;
                for (int i = start; i < count; i++) {
                    objs.Add(GameObject.Instantiate(item,transform));

                }
            }

        }

        private bool Check() {
            if (item == null || row == 0) {
                Debug.LogError("list param error");
                return false;
            }
            return true;
        }

        private void EnableItem(RectTransform item,bool isShow) {
            switch (enableType) {
                case EnableType.Active:
                    item.gameObject.SetActive(isShow);
                    break;
                case EnableType.Pos:
                    var pos = isShow ? Vector3.zero : hidePos;
                    item.anchoredPosition = pos;
                    break;
                case EnableType.Scale:
                    var scale = isShow ? 1f : 0f;
                    item.localScale = new Vector3(scale,scale,scale);
                    break;
            }
        }

        private void ReSize() {
            var maxX = realColumn * size.x + (realColumn - 1) * space.x;
            var maxY = realRow * size.y + (realRow - 1) * space.y;
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,maxX);
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,maxY);
        }


#if UNITY_EDITOR
        [ContextMenu("Build50")]
        private void Build50() {
            if (Application.isPlaying) Build(50);
        }
        [ContextMenu("Build20")]
        private void Build20() {
            if (Application.isPlaying) Build(20);
        }
        [ContextMenu("Build10")]
        private void Build10() {
            if (Application.isPlaying) Build(10);
        }
#endif
    }
}