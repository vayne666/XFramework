using System;
using UnityEngine;
using UnityEngine.Events;
using XFramework;

namespace XHotfix {

    public enum PanelState {
        None = 0,
        Loading,
        Loaded,
        Open,
        Hide,
    }

    public class Panel {
        public Transform transform;
        public GameObject gameObject;
        public Canvas canvas;
        public Action OnOpenComplete;

        public int layer;
        public PanelState state;
        public object openParam;
        private int order;
        public int Order {
            get { return order; }
            set {
                if (order != value) {
                    canvas.sortingOrder = value;
                }
                order = value;
            }
        }

        public bool IsOpen {
            get { return isOpen; }
        }
        private bool isOpen;


        #region virtual

        /// <summary>
        /// 第一次打开，只执行一次
        /// </summary>
        public virtual void OnInit() {
            InitComponent();
            OnOpenComplete?.Invoke();
            OnOpenComplete = null;
        }

        public virtual void InitComponent() {
        }

        public virtual void OnOpen(object param) {
            if (state != PanelState.Open) {
                SubscribeEvent();
                state = PanelState.Open;
            }
        }

        /// <summary>
        /// 每次隐藏时执行
        /// </summary>
        public virtual void OnHide() {
            UnSubscribeEvent();
            state = PanelState.Hide;
        }

        /// <summary>
        /// 删除时执行，同时也会销毁资源，只执行一次
        /// </summary>
        public virtual void OnDestroy() {
            UnSubscribeEvent();
        }


        /// <summary>
        /// 显示时调用
        /// </summary>
        public virtual void SubscribeEvent() {

        }


        /// <summary>
        /// 隐藏时调用
        /// </summary>
        public virtual void UnSubscribeEvent() {

        }

        #endregion



        protected T FindChild<T>(string path) where T : UnityEngine.Object {
            var trs = this.transform.Find(path);
            return trs != null ? trs.GetComponent<T>() : null;
        }

        protected Transform FindChild(string path) {
            var trs = this.transform.Find(path);
            return trs;
        }


        protected void AddBtnListener(string path,UnityAction handler) {
            var comp = FindChild<XButton>(path);
            if (comp != null) comp.onClick.AddListener(handler);
        }

        protected void AddTogListener(string path,UnityAction<bool> handler) {
            var comp = FindChild<XToggle>(path);
            if (comp != null) comp.onValueChanged.AddListener(handler);
        }

        protected void SetText(string path,string content) {
            var text = FindChild<XTextLegacy>(path);
            if (text != null) text.text = content;
        }

        protected void SetTextMesh(string path,string content) {
            var text = FindChild<XText>(path);
            if (text != null) text.text = content;
        }




        protected void DestroySelf() {
            PanelManager.Ins.Destroy(GetType());
        }


    }
}
