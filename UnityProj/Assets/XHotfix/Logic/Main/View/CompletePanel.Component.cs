using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改=======================
    /// </summary>
    public partial class CompletePanel {
        private XButton btnNext;
        private XButton btnReplay;
        private XTextTmp txtTips;

        public override void InitComponent() {
            btnNext = FindChild<XButton>("btnNext");
            btnNext.AddOnClickEvent(NextOnClick);
            btnReplay = FindChild<XButton>("btnReplay");
            btnReplay.AddOnClickEvent(ReplayOnClick);
            txtTips = FindChild<XTextTmp>("txtTips");

        }
    }
}