using UnityEngine;

namespace XFramework {

    internal class SetActiveRule : IPoolRule {

        public void Get(GameObject go) {
            go.SetActive(true);
        }

        public void Return(GameObject go) {
            go.SetActive(false);
        }
    }
}