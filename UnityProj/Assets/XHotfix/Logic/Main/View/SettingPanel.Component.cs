using UnityEngine;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改=======================
    /// </summary>
    public partial class SettingPanel {
        protected XButton btnMask;
        protected XButton btnClose;
        protected XToggle togAudio;

        public override void InitComponent() {
            btnMask = FindChild<XButton>("btnMask");
            btnMask.AddOnClickEvent(BtnMaskOnClick);
            btnClose = FindChild<XButton>("btnClose");
            btnClose.AddOnClickEvent(BtnCloseOnClick);
            togAudio = FindChild<XToggle>("togAudio");
            togAudio.AddOnValueChange(TogAudioOnValueChange);

        }
    }
}