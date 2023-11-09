
using UnityEngine;
using XFramework;

namespace XHotfix {

    [PanelConfig("UI/Main/MainUIPanel.prefab",PanelLayer.Window)]
    public partial class MainUIPanel : Panel {

        private int curPoint;
        private int maxPoint;

        public override void OnInit() {
            base.OnInit();
            GameData.Ins.InMatchData.level.AddListener(OnLevelChange,true);
            GameData.Ins.InMatchData.step.AddListener(OnStepChange,true);
            GameData.Ins.InMatchData.completePoint.AddListener(OnCurPointChange,true);
            GameData.Ins.InMatchData.totalPoint.AddListener(OnMaxPointChange,true);
        }

        public override void OnOpen(object param) {
            base.OnOpen(param);
            OnTragetPointChange(0,0);
        }

        public override void OnRefresh(object param) {
            base.OnRefresh(param);
        }

        public override void OnHide() {
            base.OnHide();
        }

        public override void OnDestroy() {
            base.OnDestroy();
            GameData.Ins.InMatchData.level.RemoveListener(OnLevelChange);
            GameData.Ins.InMatchData.step.RemoveListener(OnStepChange);
            GameData.Ins.InMatchData.completePoint.RemoveListener(OnCurPointChange);
            GameData.Ins.InMatchData.totalPoint.RemoveListener(OnMaxPointChange);
        }

        private void SettingOnClick() {
            PanelManager.Ins.Open<SettingPanel>();
        }

        private void ResetOnClick() {
            GameManager.Ins.ResetGame();
        }

        private void BackOnClick() {
            if (GameData.Ins.CanUseRevokeItem) {
                GameManager.Ins.Back();
            } else {
                Debug.Log("道具不足");
            }

        }

        private void RemoveOnClick() {
            Debug.Log("RemoveOnClick 11111");
            if (GameManager.Ins.IsShowRemove) {
                GameManager.Ins.ShowRemoveOutline();
                Debug.Log("RemoveOnClick 22222");
                return;
            }
            Debug.Log("RemoveOnClick 33333333");
            if (GameData.Ins.CanUseRemoveItem) {
                GameManager.Ins.ShowRemoveOutline();
            } else {
                Debug.Log("道具不足");
            }
        }

        private void OnTragetPointChange(int cur,int max) {
            //txtTarget.text = $"{GameData.Ins.InMatchData.completePoint}/{GameData.Ins.InMatchData.totalPoint}";
            //if (old != cur) {
            //    //show effect
            //}
            txtTarget.text = $"{cur}/{max}";
        }

        private void StoreOnClick() {

        }


        private void OnLevelChange(int old,int cur) {
            //txtLevel.text = $"{cur}/{GameData.Ins.MaxLevel}";
            txtLevel.text = $"level:{cur}";
        }
        private void OnStepChange(int old,int cur) {
            txtStep.text = cur.ToString();
        }

        private void OnCurPointChange(int old,int cur) {
            curPoint = cur;
            OnTragetPointChange(curPoint,maxPoint);
        }
        private void OnMaxPointChange(int old,int cur) {
            maxPoint = cur;
            OnTragetPointChange(curPoint,maxPoint);
        }
    }
}