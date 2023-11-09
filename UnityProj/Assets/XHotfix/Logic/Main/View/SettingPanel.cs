using UnityEngine;
using UnityEngine.UI;
using XFramework;

namespace XHotfix {
    [PanelConfig("UI/Main/SettingPanel.prefab",PanelLayer.Window)]
    public partial class SettingPanel : Panel {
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

        private void MaskOnClick() {
            DestroySelf();
        }

        private void CloseOnClick() {
            DestroySelf();
        }
    }
}
