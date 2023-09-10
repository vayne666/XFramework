using System;
using UnityEngine;
using UnityEngine.UI;

namespace XFramework {
    public class DialogPanel : MonoBehaviour {
        private XButton btnOk, btnCanel;
        private XTextTmp txtContent;
        private Action okHandler;
        private Action cancelHandler;
        private Vector3 defPos;

        private void Awake() {
            btnOk = transform.Find("btnOk").GetComponent<XButton>();
            btnCanel = transform.Find("btnCancel").GetComponent<XButton>();
            txtContent = transform.Find("txtContent").GetComponent<XTextTmp>();
            btnOk.onClick.AddListener(OkOnClick);
            btnCanel.onClick.AddListener(CanelOnClick);
            defPos = btnOk.transform.localPosition;
        }

        public void Show(string msg,Action okCb,Action cancelCb = null) {
            this.gameObject.SetActive(true);
            txtContent.text = msg;
            okHandler = okCb;
            cancelHandler = cancelCb;
            if (cancelCb != null) {
                btnCanel.gameObject.SetActive(true);
                btnOk.transform.localPosition = defPos;
            } else {
                btnCanel.gameObject.SetActive(false);
                btnOk.transform.SetLocalPosX(0);
                //btnOk.transform.localPosition = contrePos;
            }
        }

        public void Hide() {
            this.gameObject.SetActive(false);
        }

        public void OkOnClick() {
            okHandler?.Invoke();
        }

        public void CanelOnClick() {
            cancelHandler?.Invoke();
        }
    }
}
