using UnityEngine;
namespace XFramework {

    public class XSafeArea : MonoBehaviour {
        private void Start() {
            ReSize();
        }

        public void ReSize() {
            var rectTransform = GetComponent<RectTransform>();
            if (rectTransform == null) return;
            Vector2 anchorMin = UIRoot.SafeArea.position;
            Vector2 anchorMax = UIRoot.SafeArea.position + UIRoot.SafeArea.size;
            if (UIRoot.SafeAreaFix == SafeAreaFix.Horizontal) {
                anchorMin.y = 0;
            } else if (UIRoot.SafeAreaFix == SafeAreaFix.Vertical) {
                anchorMin.x = 0;
            }
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
        }
    }
}