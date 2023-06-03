using System;
namespace XHotfix {

    public enum PanelLayer {
        Bottom = 0,
        Window,
        Dialog,
        Top,
    }

    public class PanelConfigAttribute : Attribute {
        /// <summary>
        /// 资源路径
        /// </summary>
        public string assetPath;
        /// <summary>
        /// 层级
        /// </summary>
        public PanelLayer layer;
        /// <summary>
        /// 是否从池子中取
        /// </summary>
        public bool isUsePool;
        /// <summary>
        /// 是否支持返回键关闭
        /// </summary>
        public bool isBack;
        public PanelConfigAttribute(string assetPath,PanelLayer layer = PanelLayer.Window,bool isBack = true,bool isUsePool = false) {
            this.assetPath = assetPath;
            this.isUsePool = isUsePool;
            this.layer = layer;
            this.isBack = isBack;
        }
    }
}
