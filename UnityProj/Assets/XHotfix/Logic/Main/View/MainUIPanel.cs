
using UnityEngine;
using X3rd;
using XFramework;

namespace XHotfix {

    [PanelConfig("UI/Main/MainUIPanel.prefab",PanelLayer.Window)]
    public partial class MainUIPanel : Panel {

        private int curPoint;
        private int maxPoint;

        public override void OnInit() {
            base.OnInit();
        }

        public override void SubscribeEvent() {
            GameData.Ins.InMatchData.level.AddListener(OnLevelChange,true);
            GameData.Ins.InMatchData.step.AddListener(OnStepChange,true);
            GameData.Ins.InMatchData.completePoint.AddListener(OnCurPointChange,true);
            GameData.Ins.InMatchData.totalPoint.AddListener(OnMaxPointChange,true);
            XGlobalEvent.Ins.Subscribe<int>(GameEvent.RemoveItemChange,OnRemoveItemChange);
            XGlobalEvent.Ins.Subscribe<int>(GameEvent.RevokeItemChange,OnRevokeItemChange);
        }

        public override void UnSubscribeEvent() {
            base.UnSubscribeEvent();
            GameData.Ins.InMatchData.level.RemoveListener(OnLevelChange);
            GameData.Ins.InMatchData.step.RemoveListener(OnStepChange);
            GameData.Ins.InMatchData.completePoint.RemoveListener(OnCurPointChange);
            GameData.Ins.InMatchData.totalPoint.RemoveListener(OnMaxPointChange);
            XGlobalEvent.Ins.UnSubscribe<int>(GameEvent.RemoveItemChange,OnRemoveItemChange);
            XGlobalEvent.Ins.UnSubscribe<int>(GameEvent.RevokeItemChange,OnRevokeItemChange);
        }

        public override void OnOpen(object param) {
            base.OnOpen(param);
            OnTragetPointChange(0,0);
        }


        public override void OnHide() {
            base.OnHide();
        }

        public override void OnDestroy() {
            base.OnDestroy();

        }

        private void BtnSettingOnClick() {
            PanelManager.Ins.Open<SettingPanel>();
        }

        private void BtnResetOnClick() {
            GameManager.Ins.ResetGame();
        }

        private void BtnBackOnClick() {
            if (GameData.Ins.CanUseRevokeItem) {
                GameManager.Ins.Back();
            } else {
                Debug.Log("Back Item道具不足");
            }
        }

        private void BtnRemoveOnClick() {
            if (GameManager.Ins.IsShowRemove) {
                GameManager.Ins.ShowRemoveOutline();
                return;
            }
            if (GameData.Ins.CanUseRemoveItem) {
                GameManager.Ins.ShowRemoveOutline();
            } else {
                Debug.Log("Remove 道具不足");
                ThirdManager.Ins.Ads.PlayRewardAds(null);
            }
        }

        private void OnTragetPointChange(int cur,int max) {
            //txtTarget.text = $"{GameData.Ins.InMatchData.completePoint}/{GameData.Ins.InMatchData.totalPoint}";
            //if (old != cur) {
            //    //show effect
            //}
            txtTarget.text = $"{cur}/{max}";
        }

        private void BtnStoreOnClick() {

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

        private void OnRemoveItemChange(int num) {
            goAd.SetActive(!GameData.Ins.CanUseRemoveItem);
        }

        private void OnRevokeItemChange(int num) {

        }
    }
}