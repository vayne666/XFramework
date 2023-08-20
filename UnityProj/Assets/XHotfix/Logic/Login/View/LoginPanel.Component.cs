using UnityEngine.UI;
using XFrame;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改======================= 
    /// </summary>
    public partial class LoginPanel {

            private XButton btnLogin;
            private XInputField iptName;
            private XInputField iptPwd;

        public override void InitComponent() {
            btnLogin = FindChild<XButton>("btnLogin");
            btnLogin.AddOnClickEvent(LoginOnClick);
            iptName = FindChild<XInputField>("iptName");
            iptPwd = FindChild<XInputField>("iptPwd");

        }

    }
}