using System;
using UnityEngine;
using UnityEngine.UI;

namespace XFrame {
    public class DialogPanel : MonoBehaviour {
        private Button btnOk, btnCanel;
        private Text texContent;
        private Action okCallBack;
        private Action canelCallBack;

        private Vector3 defPos;
        Vector3 contrePos = new Vector3(-19, -114, 0);

        private void Awake() {
            btnOk = transform.Find("Canvas/btnOk").GetComponent<Button>();
            btnCanel = transform.Find("Canvas/btnCancel").GetComponent<Button>();
            texContent = transform.Find("Canvas/texContent").GetComponent<Text>();
            btnOk.onClick.AddListener(OkOnClick);
            btnCanel.onClick.AddListener(CanelOnClick);
            defPos = btnOk.transform.localPosition;
        }

        public void Show(string msg, int num, Action okCb, Action canelCb = null) {
            this.gameObject.SetActive(true);
            texContent.text = msg;
            okCallBack = okCb;
            canelCallBack = canelCb;
            if (num == 2) {
                btnCanel.gameObject.SetActive(true);
                btnOk.transform.localPosition = defPos;
            } else {
                btnCanel.gameObject.SetActive(false);
                btnOk.transform.localPosition = contrePos;
            }
        }

        public void Hide() {
            this.gameObject.SetActive(false);
        }

        public void OkOnClick() {
            okCallBack?.Invoke();
        }

        public void CanelOnClick() {
            canelCallBack?.Invoke();
        }
    }
}
