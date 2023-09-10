using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改======================= 
    /// </summary>
    public partial class MainUIPanel {

            private XButton btnStart;

        public override void InitComponent() {
            btnStart = FindChild<XButton>("btnStart");
            btnStart.AddOnClickEvent(StartOnClick);

        }

    }
}