using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {
    public class XSafeArea : MonoBehaviour {
        public static Rect SafeArea { get; set; }
        private static bool isLandSpace = true;

        private static void Init() {
            SafeArea = NativeHelp.GetSafeArea();
        }



        RectTransform rectTransform;

        private void Awake() {
            rectTransform = this.GetComponent<RectTransform>();
            SafeArea = NativeHelp.GetSafeArea();
            ReSize();
        }

        public void ReSize() {
            if (rectTransform == null) return;
            Vector2 anchorMin = SafeArea.position;
            Vector2 anchorMax = SafeArea.position + SafeArea.size;
            if (isLandSpace)
                anchorMin.y = 0;
            else
                anchorMin.x = 0;
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
        }
    }







}
