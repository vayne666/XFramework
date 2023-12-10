using UnityEngine;

namespace XFramework {
    [DisallowMultipleComponent]
    public class TweenScale : MonoBehaviour {
        public AnimationCurve curve;
        public Vector3 from;
        public Vector3 to;
        public float duration;

        private float cur;
        private bool inProgress = false;
        private Vector3 offset;

        private void OnEnable() {
            transform.localScale = from;
            inProgress = true;
            cur = 0;
            offset = to - from;
        }


        void Update() {
            if (!inProgress) return;
            cur += Time.deltaTime;
            var t = cur / duration;
            t = curve.Evaluate(t);
            transform.localScale = new Vector3(from.x + offset.x * t,from.y + offset.y * t,from.z + offset.z * t);
            if (cur >= duration) {
                inProgress = false;
                cur = 0;
            }
        }
    }
}
