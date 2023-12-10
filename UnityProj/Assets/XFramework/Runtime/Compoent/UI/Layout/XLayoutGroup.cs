using UnityEngine;

namespace XFramework {
    public enum LayoutGroupType {
        Horizontal = 0,
        Vertical,
    }
    public class XLayoutGroup : MonoBehaviour {
        public float offset;


        public void Refresh() {
            var count = transform.childCount;
            var startPos = transform.position;
            //transform.GetComponent<RectTransform>()
            for (int i = 0; i < count; i++) {
                var item = transform.GetChild(i);
                if (!item.gameObject.activeSelf) continue;

            }
        }

    }
}
