using UnityEngine;

namespace XFramework {
    internal class SetLayerRule : IPoolRule {
        int activeLayer = 0;
        int hideLayer = 20;
        public void Get(GameObject go) {
            go.transform.SetLayer(activeLayer);
        }
        public void Return(GameObject go) {
            go.transform.SetLayer(hideLayer);
        }
    }
}
