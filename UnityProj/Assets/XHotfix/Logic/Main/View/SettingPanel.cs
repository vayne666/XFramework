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

      

        public override void OnHide() {
            base.OnHide();
        }
        public override void OnDestroy() {
            base.OnDestroy();
        }

        private void BtnMaskOnClick() {
            DestroySelf();
        }

        private void BtnCloseOnClick() {
            DestroySelf();
        }

        private void TogAudioOnValueChange(bool value) {

        }
    }
}
