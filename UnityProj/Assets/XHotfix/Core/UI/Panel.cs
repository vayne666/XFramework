using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XHotfix {
    public class Panel {
        public Transform transform;
        public GameObject gameObject;







        #region virtual

        /// <summary>
        /// 第一次打开，只执行一次
        /// </summary>
        public virtual void OnInit() {
            InitComponent();
        }

        public virtual void InitComponent() {
        }

        /// <summary>
        /// 每次显示时执行一次
        /// </summary>
        public virtual void OnOpen() {
            SubscribeEvent();
        }

        public virtual void OnOpen(object param) {
            SubscribeEvent();
        }

        /// <summary>
        /// 每次隐藏时执行
        /// </summary>
        public virtual void OnHide() {
            UnSubscribeEvent();
        }

        /// <summary>
        /// 删除时执行，同时也会销毁资源，只执行一次
        /// </summary>
        public virtual void OnDestroy() {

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
    }
}
