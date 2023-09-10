using XFramework;
namespace XHotfix {
    [PanelConfig("UI/Login/LoginPanel.prefab",PanelLayer.Window)]
    public partial class LoginPanel : Panel {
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

        private void LoginOnClick() {
            var name = iptName.text;
            var pwd = iptPwd.text;
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pwd)) {
                XLog.Info("name or pwd null");
                return;
            }
            XLog.Info($"name:{name},pwd:{pwd}");
            PanelManager.Ins.Open<MainUIPanel>(() => {
                PanelManager.Ins.Destroy<LoginPanel>();
            });
        }
    }
}
