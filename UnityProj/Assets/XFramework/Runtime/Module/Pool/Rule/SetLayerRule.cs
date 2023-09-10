using UnityEngine;

namespace XFramework {

    internal class SetLayerRule : IPoolRule {
        private int activeLayer = 0;
        private int hideLayer = 20;

        public void Get(GameObject go) {
            go.transform.SetLayer(activeLayer);
        }

        public void Return(GameObject go) {
            go.transform.SetLayer(hideLayer);
        }
    }
}