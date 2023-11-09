using UnityEngine;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改=======================
    /// </summary>
    public partial class SettingPanel {
            private XButton btnMask;
            private XButton btnClose;

        public override void InitComponent() {
            btnMask = FindChild<XButton>("btnMask");
            btnMask.AddOnClickEvent(MaskOnClick);
            btnClose = FindChild<XButton>("trsConetn/btnClose");
            btnClose.AddOnClickEvent(CloseOnClick);

        }
    }
}