using UnityEngine;

namespace XFramework {
    public class XTextBackGround : MonoBehaviour {
        public XText text;
        public int xOffset;
        public int yOffset;

        private void Start() {
            Refresh();
        }


        [ContextMenu("Refresh")]
        public void Refresh() {
            if (text == null) return;
            float w = text.preferredWidth;
            float h = text.preferredHeight;
            var rect = this.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(w + xOffset,h + yOffset);
        }

    }
}
