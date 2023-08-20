using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/*
namespace XFrame {

    public class VListView : MonoBehaviour {

        public ScrollRect scrollRect;
        public RectTransform content;
        public RectTransform template;
        public Vector2 offset;
        public int row;
        public int column;
        public ListLayout direction;
        public EnableType enableType;
        public bool isTest;
        private GameObject templateGo;
        private Vector2 size;
        [HideInInspector]
        public Action<int,GameObject> onUpdateItem;

        private List<GameObject> items;

        private Vector3 hidePos = new Vector3(20000,20000,20000);
        private int realRow;
        private int realCol;

        void Start() {
            Init();
        }
        private void Init() {
            if (scrollRect == null || content == null || template == null) {
                Debug.LogError("缺失参数");
                return;
            }
            templateGo = template.gameObject;
            size = template.sizeDelta;
            scrollRect.horizontal = direction == ListLayout.Horizontal;
            scrollRect.vertical = direction == ListLayout.Vertical;
            scrollRect.onValueChanged.RemoveAllListeners();
            EnableItem(templateGo,false);
            switch (direction) {
                case ListLayout.Horizontal:
                    scrollRect.horizontalNormalizedPosition = 0;
                    break;
                case ListLayout.Vertical:
                    scrollRect.verticalNormalizedPosition = 1;
                    break;
            }
            if (isTest) {
                Build(100);
            }
        }

        private void AddChildByRow(int row) {

            if (items.Count > (row + 1) * column) {

            }

            var real = row + 3;
            for (int i = 0; i < this.column; i++) {
                var idx = real * this.column + i;
                Debug.LogError("add idx:" + idx);
                CreateGameObjectByIdx(idx);
            }
        }

        /// <summary>
        /// 生成列表
        /// </summary>
        /// <param name="num"></param>
        public void Build(int num) {
            if (items == null) {
                items = new List<GameObject>(num);
            }

            // 横向 行数固定 列数  纵向 列数固定 行数
            realRow = direction == ListLayout.Horizontal ? row : Mathf.CeilToInt((float)num / column);
            realCol = direction == ListLayout.Vertical ? column : Mathf.CeilToInt((float)num / row);
            float w = size.x * realCol + (offset.x * (realCol - 1));
            float h = size.y * realRow + (offset.y * (realRow - 1));
            w -= content.rect.size.x;
            // Resize content
            switch (direction) {
                case ListLayout.Horizontal:
                    content.sizeDelta = new Vector2(w,h);
                    break;
                case ListLayout.Vertical:
                    content.sizeDelta = new Vector2(0,h);
                    break;
            }
            //Debug.LogError($"rew{content.rect.size.x}  reh{content.rect.size.y}");
            for (int i = 0; i < num; i++) {
                CreateGameObjectByIdx(i);
            }
        }
        private void CreateGameObjectByIdx(int idx) {
            GameObject go = null;
            //Debug.LogError($"idx{idx} count{items.Count}");
            if (idx >= items.Count) {
                go = GameObject.Instantiate(templateGo,content);
                items.Add(go);
            } else {
                go = items[idx];
            }
            EnableItem(go,true);
            go.name = idx.ToString();
            go.transform.localPosition = GetLocalPosByIdx(idx);
            onUpdateItem?.Invoke(idx,go);
        }
        private Vector2 GetLocalPosByIdx(int idx) {
            Vector2 pos = Vector2.zero;
            switch (direction) {
                case ListLayout.Horizontal:

                    pos.x = (idx / realRow + 0.5f) * (size.x + offset.x);
                    pos.y = -(idx % realRow + 0.5f) * (size.x + offset.y);

                    break;
                case ListLayout.Vertical:
                    pos.x = (idx % realCol + 0.5f) * (size.x + offset.x);
                    pos.y = -(idx / realCol + 0.5f) * (size.x + offset.y);
                    break;
            }


            return pos;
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
    }
}
*/