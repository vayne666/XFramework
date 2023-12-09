using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using XFramework;

namespace XHotfix {
    [PanelConfig("UI/Common/TipsPanel.prefab",PanelLayer.Top,false)]
    public partial class TipsPanel : Panel {

        /// <summary>
        ///同时显示个数
        /// </summary>
        public static int ShowTipsMaxCount = 3;
        /// <summary>
        /// tips显示时间
        /// </summary>
        public static float ShowTipsTime = 1;


        private Queue<string> tipsQueue = new();
        private Dictionary<int,Tween> id2Tween = new();
        private int showCount = 0;
        private long timerId;
        public override void OnInit() {
            base.OnInit();
            timerId = XTimer.Ins.Wait(1,OnUpdate,-1);
        }
        public override void OnOpen(object param) {
            base.OnOpen(param);
        }
        
        public override void OnHide() {
            base.OnHide();
        }
        public override void OnDestroy() {
            base.OnDestroy();
            XTimer.Ins.Remove(timerId);
        }

        public void ShowTips(string tips) {
            //XLog.Info($"ShowTips:{tips}");
            if (showCount >= ShowTipsMaxCount) {
                tipsQueue.Enqueue(tips);
            } else {
                ShowTipsInternal(tips);
            }
        }

        private void OnUpdate() {
            if (tipsQueue.Count > 0 && showCount < ShowTipsMaxCount) {
                ShowTipsInternal(tipsQueue.Dequeue());
            }
        }

        public void Clear() {
            if (id2Tween.Count > 0) {
                var list = id2Tween.Values.ToList();
                foreach (var item in list) {
                    item.Kill(true);
                }
            }
            id2Tween.Clear();
            tipsQueue.Clear();
        }

        private void ShowTipsInternal(string tips) {
            var go = XObjectPool.Ins.Get("UI/Common/TipsItem.prefab",PoolType.MovePos);
            var trs = go.transform;
            trs.SetParent(transform);
            trs.ResetTransform();
            trs.Find("txtContent").GetComponent<XText>().text = tips;
            var tween = trs.DOLocalMoveY(250,ShowTipsTime).OnComplete(() => {
                OnComplete(go);
            });
            showCount++;
            id2Tween.Add(go.GetInstanceID(),tween);
        }

        private void OnComplete(GameObject go) {
            var id = go.GetInstanceID();
            id2Tween.Remove(id);
            XObjectPool.Ins.Cahce(go);
            showCount--;
        }

    }
}
