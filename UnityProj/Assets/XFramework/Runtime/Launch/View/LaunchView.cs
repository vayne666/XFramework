using System;
using UnityEngine;
namespace XFramework {
    public class LaunchView : Singleton<LaunchView> {
        public LoadingPanel loadingPanel;
        public DialogPanel dialogPanel;

        public void ShowLoading() {
            if (loadingPanel == null) {
                var go = XEngine.ResLoader.Load<GameObject>("Init/LoadingPanel.prefab");
                loadingPanel = GameObject.Instantiate(go,UIRoot.RootCanvas.transform).GetComponent<LoadingPanel>();
            }
            XLog.Info("ShowLoading");
            loadingPanel.Show();
        }

        public void HideLoading() {
            if (loadingPanel != null) {
                loadingPanel.Hide();
            }
        }

        public void ShowFakerLoading(Action onComplete) {
            loadingPanel.ShowFakerLoading(onComplete);
        }


        public void SetLoadingMessage(string message) {
            XLog.Info($"Loading message: {message}");
            var str = I18nManager.Ins.GetText(message);
            //loadingPanel?.SetMessage(str);
        }

        public void SetLoadingProgress(long cur,long total) {
            float progress = (float)cur / total;
            loadingPanel?.SetProgress(progress);
            loadingPanel?.SetMessage($"{CommonUtil.Byte2Mb(cur)}/{CommonUtil.Byte2Mb(total)}");
        }


        public void ShowDialog(string message,Action onConfirm,Action onCancel = null) {
            if (dialogPanel == null) {
                var go = XEngine.ResLoader.Load<GameObject>("Init/DialogPanel.prefab");
                dialogPanel = GameObject.Instantiate(go,UIRoot.RootCanvas.transform).GetComponent<DialogPanel>();
            }
            XLog.Info("ShowDialog");
            var msg = I18nManager.Ins.GetText(message);
            dialogPanel.Show(msg,onConfirm,onCancel);
        }

        public void CloseUI() {
            if (loadingPanel != null) {
                GameObject.Destroy(loadingPanel.gameObject);
                loadingPanel = null;
                XEngine.ResLoader.UnLoad("Init/LoadingPanel.prefab");
            }
            if (dialogPanel != null) {
                GameObject.Destroy(dialogPanel.gameObject);
                loadingPanel = null;
                XEngine.ResLoader.UnLoad("Init/DialogPanel.prefab");
            }
        }

    }
}
