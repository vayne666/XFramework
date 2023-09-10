using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace XFramework {

    public class LoadingPanel : MonoBehaviour {
        private Slider sldPro;
        private XTextTmp txtMsg;
        private float fakerTime;
        private float curTime;
        private Action onLoadingComplete;

        private void Awake() {
            fakerTime = GameConfig.Ins.fakerLoading;
            sldPro = transform.Find("sldPro").GetComponent<Slider>();
            txtMsg = transform.Find("txtMsg").GetComponent<XTextTmp>();
        }

        public void SetMessage(string message) {
            txtMsg.text = message;
        }

        public void SetProgress(float progress) {
            sldPro.value = progress;
        }

        public void Show() {
            sldPro.value = 0;
            txtMsg.text = "";
            gameObject.SetActive(true);
        }

        public void Hide() {
            gameObject.SetActive(false);
        }

        public void ShowFakerLoading(Action onComplete) {
            StartCoroutine(FakerLoading());
            onLoadingComplete = onComplete;
        }

        private IEnumerator FakerLoading() {
            while (curTime < fakerTime) {
                curTime += Time.deltaTime;
                SetProgress(curTime / fakerTime);
                yield return null;
            }
            onLoadingComplete?.Invoke();
            XLog.Info("onLoadingComplete");
        }
    }
}