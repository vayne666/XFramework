using UnityEngine;

namespace XFramework {
    public class TweenScale : MonoBehaviour {
        public Vector3 from;
        public Vector3 to;
        public float duration;

        float cur;
        bool inProgress = false;
        private void OnEnable() {
            transform.localScale = from;
            inProgress = true;
        }


        void Update() {
            if (!inProgress) return;
            cur += Time.deltaTime;
            transform.localScale = Vector3.Lerp(from,to,cur / duration);
            if (cur >= duration) {
                inProgress = false;
                cur = 0;
            }
        }
    }
}
