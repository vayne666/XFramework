using UnityEngine;
using UnityEngine.UI;

namespace XFrame {
    public class LoadingPanel : MonoBehaviour {




        private Slider sldPro;
        private Text txtMsg;

        private void Awake() {
            sldPro = transform.Find("Canvas/BG/Slider").GetComponent<Slider>();
            txtMsg = transform.Find("Canvas/BG/txtMsg").GetComponent<Text>();
        }


        public void SetMsg(string msg) {
            txtMsg.text = msg;
        }
        public void SetCurrenProgress(float progress) {
            sldPro.value = progress;
        }

        

    }
}
