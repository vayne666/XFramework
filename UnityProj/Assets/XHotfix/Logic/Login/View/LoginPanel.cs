using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using XFrame;
namespace XHotfix {
    [PanelConfig("UI/Login/LoginWindow.prefab",PanelLayer.Window)]
    public class LoginPanel : Panel {
        TMP_InputField iptName;
        TMP_InputField iptPwd;
        public override void OnInit() {
            base.OnInit();
        }

        public override void InitComponent() {
            base.InitComponent();
            AddBtnListener("btnLogin",OnClick);
            iptName = FindChild<TMP_InputField>("iptName");
            iptPwd = FindChild<TMP_InputField>("iptPwd");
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

        private void OnClick() {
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
