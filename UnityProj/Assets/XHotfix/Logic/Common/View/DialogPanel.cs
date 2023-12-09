using UnityEngine;
using UnityEngine.UI;
using XFramework;

namespace XHotfix {
    [PanelConfig("UI/Common/DialogPanel.prefab",PanelLayer.Window)]
    public partial class DialogPanel : Panel {
        DialogInfo dialogInfo;
        public override void OnInit() {
            base.OnInit();
        }
        public override void OnOpen(object param) {
            base.OnOpen(param);
            dialogInfo = (DialogInfo)param;
            txtConfirm.text = dialogInfo.confirmText;
            txtCancel.text = dialogInfo.cancelText;
            txtTiltle.text = dialogInfo.title;
            txtMessage.text = dialogInfo.message;
            RefreshButton();
        }

        public override void OnHide() {
            base.OnHide();
        }
        public override void OnDestroy() {
            base.OnDestroy();
        }

        private void BtnConfirmOnClick() {
            dialogInfo.confirmHandler?.Invoke();
            DestroySelf();
        }

        private void BtnCancelOnClick() {
            dialogInfo.cancelHandler?.Invoke();
            DestroySelf();
        }

        private void BtnCloseOnClick() {
            BtnCancelOnClick();
        }

        private void RefreshButton() {
            if (dialogInfo.cancelHandler == null) {
                btnConfirm.transform.SetLocalPosX(0);
                btnCancel.gameObject.SetActive(false);
            }
        }

    }
}
