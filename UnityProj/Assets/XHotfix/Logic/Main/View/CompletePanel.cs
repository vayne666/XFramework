using UnityEngine;
using UnityEngine.UI;
using XFramework;

namespace XHotfix {
    [PanelConfig("UI/Main/CompletePanel.prefab",PanelLayer.Window)]
    public partial class CompletePanel : Panel {
        public override void OnInit() {
            base.OnInit();
        }
        public override void OnOpen(object param) {
            base.OnOpen(param);
            int step = GameData.Ins.InMatchData.step.Value;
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

        private void NextOnClick() {
            GameManager.Ins.StartGameNext();
            DestroySelf();
        }
        private void ReplayOnClick() {
            GameManager.Ins.StartGameCurrent();
            DestroySelf();
        }
    }
}
