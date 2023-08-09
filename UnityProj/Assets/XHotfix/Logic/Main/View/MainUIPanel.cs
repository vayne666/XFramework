using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace XHotfix {
    [PanelConfig("UI/Main/MainWindow.prefab",PanelLayer.Window)]
    public class MainUIPanel : Panel {
        public override void OnInit() {
            base.OnInit();
        }

        public override void InitComponent() {
            base.InitComponent();
            AddBtnListener("btnStart",OnClick);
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

        }

    }
}
