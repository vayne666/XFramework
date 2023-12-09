using UnityEngine;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改=======================
    /// </summary>
    public partial class DialogPanel {
        protected XButton btnConfirm;
        protected XText txtConfirm;
        protected XButton btnCancel;
        protected XText txtCancel;
        protected XText txtTiltle;
        protected XText txtMessage;
        protected XButton btnClose;

        public override void InitComponent() {
            btnConfirm = FindChild<XButton>("btnConfirm");
            btnConfirm.AddOnClickEvent(BtnConfirmOnClick);
            txtConfirm = FindChild<XText>("btnConfirm/txtConfirm");
            btnCancel = FindChild<XButton>("btnCancel");
            btnCancel.AddOnClickEvent(BtnCancelOnClick);
            txtCancel = FindChild<XText>("btnCancel/txtCancel");
            txtTiltle = FindChild<XText>("txtTiltle");
            txtMessage = FindChild<XText>("txtMessage");
            btnClose = FindChild<XButton>("btnClose");
            btnClose.AddOnClickEvent(BtnCloseOnClick);

        }
    }
}