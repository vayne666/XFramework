using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace XFrame {
    public class XButton : Button {
        //private static string defAudio = string.Empty;
        //public static Action<string> OnPlayAudio;

        public bool isScale = true;
        public Vector3 targetScale = new(0.8f, 0.8f, 0.8f);
        public float clickInterval = 0.2f;
        private float lastClickTime = 0;
        public string audioName;


        //public static void SetDefaultAudio(string audioName) {
        //    defAudio = audioName;
        //}


        public override void OnPointerDown(PointerEventData eventData) {
            base.OnPointerDown(eventData);
            if (isScale) {
                transform.localScale = targetScale;
            }
        }

        public override void OnPointerUp(PointerEventData eventData) {
            base.OnPointerUp(eventData);
            if (isScale) {
                transform.localScale = Vector3.one;
            }
        }

        public override void OnPointerClick(PointerEventData eventData) {
            if (clickInterval > 0) {
                var currentTime = Time.realtimeSinceStartup;
                if (currentTime - lastClickTime > clickInterval) {
                    OnClick(eventData);
                    lastClickTime = currentTime;
                }
            } else {
                OnClick(eventData);
            }
        }

        public void SetOnClickEvent(UnityAction callBack) {
            onClick.RemoveAllListeners();
            onClick.AddListener(callBack);
        }

        private void OnClick(PointerEventData eventData) {
            base.OnPointerClick(eventData);
            if (string.IsNullOrEmpty(audioName)) {
                Debug.Log("");  
            }
        }
    }
}