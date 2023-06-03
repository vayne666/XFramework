using System;
using UnityEngine;
using UnityEngine.Events;
using XFrame;

namespace XHotfix {
    public class Panel {
        public Action OnOpenComplete;
        public Transform transform;
        public GameObject gameObject;
        public int order;
        public int layer;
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
        }

        public virtual void InitComponent() {
        }

        public virtual void OnOpen(object param) {
            if (isOpen) {
                OnRefresh(param);
            } else {
                SubscribeEvent();
                isOpen = true;
            }
        }


        /// <summary>
        /// 比如已经是Open状态，则调用此函数
        /// </summary>
        /// <param name="param"></param>
        public virtual void OnRefresh(object param) {

        }

        /// <summary>
        /// 每次隐藏时执行
        /// </summary>
        public virtual void OnHide() {
            UnSubscribeEvent();
            isOpen = false;
        }

        /// <summary>
        /// 删除时执行，同时也会销毁资源，只执行一次
        /// </summary>
        public virtual void OnDestroy() {
            UnSubscribeEvent();
        }


        /// <summary>
        /// 每次显示时调用
        /// </summary>
        public virtual void SubscribeEvent() {

        }


        /// <summary>
        /// 隐藏时调用
        /// </summary>
        public virtual void UnSubscribeEvent() {

        }

        #endregion












        protected T FindChild<T>(string path) where T : Component {
            var trs = this.transform.Find(path);
            return trs.GetComponent<T>();
        }

        protected Transform FindChild(string path) {
            var trs = this.transform.Find(path);
            return trs;
        }

        protected void AddBtnListener(string path,UnityAction onClick) {
            FindChild<XButton>(path).onClick.AddListener(onClick);
        }


    }
}
