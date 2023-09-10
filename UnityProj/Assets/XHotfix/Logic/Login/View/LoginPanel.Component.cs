using UnityEngine;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改======================= 
    /// </summary>
    public partial class LoginPanel {

            private XButton btnLogin;
            private XInputFieldTmp iptName;
            private XInputFieldTmp iptPwd;

        public override void InitComponent() {
            btnLogin = FindChild<XButton>("btnLogin");
            btnLogin.AddOnClickEvent(LoginOnClick);
            iptName = FindChild<XInputFieldTmp>("iptName");
            iptPwd = FindChild<XInputFieldTmp>("iptPwd");

        }

    }
}