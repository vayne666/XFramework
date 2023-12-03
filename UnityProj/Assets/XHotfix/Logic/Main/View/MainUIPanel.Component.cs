using UnityEngine;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改=======================
    /// </summary>
    public partial class MainUIPanel {
        protected XButton btnSetting;
        protected XTextTmp txtLevel;
        protected XTextTmp txtStep;
        protected XTextTmp txtTarget;
        protected XButton btnStore;
        protected XButton btnBack;
        protected XButton btnRemove;
         protected GameObject goAd;
        protected XButton btnReset;

        public override void InitComponent() {
            btnSetting = FindChild<XButton>("Top/btnSetting");
            btnSetting.AddOnClickEvent(BtnSettingOnClick);
            txtLevel = FindChild<XTextTmp>("Top/txtLevel");
            txtStep = FindChild<XTextTmp>("Top/txtStep");
            txtTarget = FindChild<XTextTmp>("Top/txtTarget");
            btnStore = FindChild<XButton>("Top/btnStore");
            btnStore.AddOnClickEvent(BtnStoreOnClick);
            btnBack = FindChild<XButton>("Down/btnBack");
            btnBack.AddOnClickEvent(BtnBackOnClick);
            btnRemove = FindChild<XButton>("Down/btnRemove");
            btnRemove.AddOnClickEvent(BtnRemoveOnClick);
            goAd = FindChild("Down/btnRemove/goAd").gameObject;
            btnReset = FindChild<XButton>("Down/btnReset");
            btnReset.AddOnClickEvent(BtnResetOnClick);

        }
    }
}