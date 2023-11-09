using UnityEngine;
using UnityEngine.UI;
using XFramework;

namespace XHotfix {
    [PanelConfig("UI/Common/LoadingPanel.prefab",PanelLayer.Window)]
    public partial class LoadingPanel : Panel {
        public override void OnInit() {
            base.OnInit();
        }
        public override void OnOpen(object param) {
            base.OnOpen(param);
        }

        public override void OnRefresh(object param) {
            base.OnRefresh(param);
        }

        public override void OnHide() {
            base.OnHide();
        }
        public override void OnDestroy() {
            base.OnDestroy();
        }
    }
}
