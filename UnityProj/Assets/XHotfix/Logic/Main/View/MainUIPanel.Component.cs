using UnityEngine;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改=======================
    /// </summary>
    public partial class MainUIPanel {
            private XButton btnSetting;
            private XTextTmp txtLevel;
            private XTextTmp txtStep;
            private XTextTmp txtTarget;
            private XButton btnStore;
            private XButton btnBack;
            private XButton btnRemove;
            private XButton btnReset;

        public override void InitComponent() {
            btnSetting = FindChild<XButton>("Top/btnSetting");
            btnSetting.AddOnClickEvent(SettingOnClick);
            txtLevel = FindChild<XTextTmp>("Top/txtLevel");
            txtStep = FindChild<XTextTmp>("Top/txtStep");
            txtTarget = FindChild<XTextTmp>("Top/txtTarget");
            btnStore = FindChild<XButton>("Top/btnStore");
            btnStore.AddOnClickEvent(StoreOnClick);
            btnBack = FindChild<XButton>("Down/btnBack");
            btnBack.AddOnClickEvent(BackOnClick);
            btnRemove = FindChild<XButton>("Down/btnRemove");
            btnRemove.AddOnClickEvent(RemoveOnClick);
            btnReset = FindChild<XButton>("Down/btnReset");
            btnReset.AddOnClickEvent(ResetOnClick);

        }
    }
}