using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
namespace XFrame {
    public class VirtualListView : MonoBehaviour {

        public ScrollRect scrollRect;
        public RectTransform content;
        public RectTransform template;
        public EnableType enableType;
        public ListLayout direction;

        public Vector2 offset;
        private Vector2 gridSize;
        public int viewLine;
        public int viewItemCount;
        //public float offset;
        public bool isTest;

        LinkedList<GameObject> list = new LinkedList<GameObject>();
        Queue<LinkedListNode<GameObject>> pool = new Queue<LinkedListNode<GameObject>>();
        private Vector3 hidePos = new Vector3(20000,20000,20000);
        private int lastIndex;
        [HideInInspector]
        public Action<int,GameObject> onUpdateItem;

        int maxLine;
        int maxNum;
        void Start() {

            Init();
        }
        private void Init() {
            if (scrollRect == null || content == null || template == null) {
                Debug.LogError("缺失参数");
                return;
            }
            scrollRect.horizontal = direction == ListLayout.Horizontal;
            scrollRect.vertical = direction == ListLayout.Vertical;
            scrollRect.onValueChanged.RemoveAllListeners();
            scrollRect.onValueChanged.AddListener(OnValueChange);
            gridSize = template.sizeDelta;
            EnableItem(template.gameObject,false);
            switch (direction) {
                case ListLayout.Horizontal:
                    scrollRect.horizontalNormalizedPosition = 0;
                    lastIndex = 0;
                    break;
                case ListLayout.Vertical:
                    scrollRect.verticalNormalizedPosition = 1;
                    lastIndex = 0;
                    break;
            }
            if (isTest) {
                Build(100);
            }
        }


        public void Build(int num) {
            maxLine = Mathf.CeilToInt((float)num / viewItemCount);
            maxNum = num;
            //Debug.LogError(maxLine);
            //w -= content.rect.size.x;
            switch (direction) {
                case ListLayout.Horizontal:
                    //content.sizeDelta = new Vector2(w, h);
                    var w = gridSize.x * maxLine + offset.x * (maxLine - 1);
                    w -= content.rect.size.x;
                    content.sizeDelta = new Vector2(w,content.sizeDelta.y);
                    break;
                case ListLayout.Vertical:
                    //content.sizeDelta = new Vector2(0, h);
                    content.sizeDelta = new Vector2(content.sizeDelta.x,gridSize.y * maxLine + offset.y * (maxLine - 1));
                    break;
            }
            Debug.LogError(content.sizeDelta);
            int buildNum = viewLine * viewItemCount;
            //buildNum = num;
            for (int i = 0; i < buildNum; i++) {
                AddChild(i);
            }
        }







        private void OnValueChange(Vector2 pos) {
            switch (direction) {
                case ListLayout.Vertical:
                    float y = pos.y;
                    if (y > 1.0001f || y < -0.0001f || (y == 1.0f && content.anchoredPosition.y < -1)) {
                        return;
                    }
                    break;

                case ListLayout.Horizontal:
                    float x = pos.x;
                    if (x < -0.0001f || x > 1.0001f || (x == 0.0f && content.anchoredPosition.x > 1)) {
                        return;
                    }
                    break;
            }


            var line = getCurScrollPerLineIndex();
            if (line == lastIndex) {
                return;
            }
            Debug.LogError("show line:" + (line));

            AddLine(lastIndex > line,line);
            lastIndex = line;

        }

        private void AddLine(bool isHead,int line) {
            var realLine = 0;
            if (isHead) {
                realLine = line - 1;
            } else {
                realLine = line + viewLine - 1;
            }
            if (realLine < 0) {
                realLine = 0;
            }

            //var start = realLine * viewItemCount;
            //var end = curScrollPerLineIndex
            //Debug.LogError("add line" + (line + viewLine));
            if (list.Count >= (viewLine + 1) * viewItemCount) {
                Recycle(!isHead);
            }
            for (int i = 0; i < viewItemCount; i++) {
                AddChild(realLine * viewItemCount + i,isHead);
            }
        }


        void AddChild(int idx,bool isHead = false) {
            if (idx >= maxNum) {
                return;
            }
            LinkedListNode<GameObject> node = null;
            if (pool.Count > 0) {
                node = pool.Dequeue();
            } else {
                var go = GameObject.Instantiate(template.gameObject,content);
                node = new LinkedListNode<GameObject>(go);
            }
            node.Value.name = idx.ToString();
            if (isHead) {
                list.AddFirst(node);
            } else {
                list.AddLast(node);
            }
            EnableItem(node.Value,true);
            node.Value.transform.localPosition = GetLocalPosByIdx(idx);
            onUpdateItem?.Invoke(idx,node.Value);
        }

        void Recycle(bool isHead) {
            int count = viewItemCount;
            while (count > 0) {
                LinkedListNode<GameObject> node = null;
                count--;
                if (isHead) {
                    node = list.First;
                    list.RemoveFirst();
                } else {
                    node = list.Last;
                    list.RemoveLast();
                }
                if (node != null) {
                    node.Value.name = node.Value.name + "_";
                    pool.Enqueue(node);
                }
            }
        }

        private void EnableItem(GameObject item,bool isShow) {
            switch (enableType) {
                case EnableType.Active:
                    item.SetActive(isShow);
                    break;
                case EnableType.Pos:
                    var pos = isShow ? Vector3.zero : hidePos;
                    item.transform.position = pos;
                    break;
            }
        }


        private Vector2 GetLocalPosByIdx(int idx) {
            Vector2 pos = Vector2.zero;
            switch (direction) {
                case ListLayout.Horizontal:

                    pos.x = (idx / viewItemCount + 0.5f) * (gridSize.x + offset.x);
                    pos.y = -(idx % viewItemCount + 0.5f) * (gridSize.x + offset.y);

                    break;
                case ListLayout.Vertical:
                    pos.x = (idx % viewItemCount + 0.5f) * (gridSize.x + offset.x);
                    pos.y = -(idx / viewItemCount + 0.5f) * (gridSize.x + offset.y);
                    //Debug.LogError($"idx{idx} x{pos.x}   y {pos.y}");
                    break;
            }


            return pos;
        }

        private int getCurScrollPerLineIndex() {

            switch (direction) {
                case ListLayout.Horizontal: //水平方向
                    return Mathf.CeilToInt(Mathf.Abs(content.anchoredPosition.x) / (gridSize.x + offset.x));

                case ListLayout.Vertical://垂着方向
                    return Mathf.CeilToInt(Mathf.Abs(content.anchoredPosition.y) / (gridSize.y + offset.y));
            }
            return 0;
        }
    }
}
*/