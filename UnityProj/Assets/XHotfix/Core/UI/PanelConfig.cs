using System;
namespace XHotfix {

    public enum PanelLayer {
        Bottom = 0,
        Window,
        Dialog,
        Top,
    }

    public class PanelConfigAttribute : Attribute {
        public string assetPath;
        public PanelLayer layer;
        public bool isBack;
        public PanelConfigAttribute(string assetPath, PanelLayer layer = PanelLayer.Window, bool isBack = true) {
            this.assetPath = assetPath;
            this.layer = layer;
            this.isBack = isBack;
        }
    }
}
