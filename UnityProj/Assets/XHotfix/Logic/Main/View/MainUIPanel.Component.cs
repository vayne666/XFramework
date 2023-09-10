using XFramework;

namespace XHotfix {

    /// <summary>
    /// =======================工具生成代码，不要修改=======================
    /// </summary>
    public partial class MainUIPanel {
        private XButton btnSetting;
        private XButton btnReset;
        private XButton btnBack;
        private XButton btnRemove;

        public override void InitComponent() {
            btnSetting = FindChild<XButton>("Top/btnSetting");
            btnSetting.AddOnClickEvent(SettingOnClick);
            btnReset = FindChild<XButton>("Top/btnReset");
            btnReset.AddOnClickEvent(ResetOnClick);
            btnBack = FindChild<XButton>("Down/btnBack");
            btnBack.AddOnClickEvent(BackOnClick);
            btnRemove = FindChild<XButton>("Down/btnRemove");
            btnRemove.AddOnClickEvent(RemoveOnClick);
        }
    }
}