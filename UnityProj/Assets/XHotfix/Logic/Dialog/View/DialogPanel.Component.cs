using UnityEngine;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改======================= 
    /// </summary>
    public partial class DialogPanel {

            private XButton btnCanel;

        public override void InitComponent() {
            btnCanel = FindChild<XButton>("btnCanel");
            btnCanel.AddOnClickEvent(CanelOnClick);

        }

    }
}