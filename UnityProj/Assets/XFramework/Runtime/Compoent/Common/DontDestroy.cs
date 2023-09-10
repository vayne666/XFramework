using UnityEngine;

namespace XFramework {
    public class DontDestroy : MonoBehaviour {

        private void Awake() {
            DontDestroyOnLoad(this);
        }
    }
}
