using UnityEngine;
using Object = UnityEngine.Object;

namespace XFrame {
    public class Asset : ResObj {
        public AssetBundleRequest request;

        public UnityEngine.Object UObj { get; set; }

        public override void OnClear() {
            UObj = null;
        }

        public override bool IsDone {
            get {
                return request == null ? isDone : request.isDone;
            }
        }

        public override float Progress => request == null ? 0 : request.progress;

        public override void LoadOnComplete() {
            base.LoadOnComplete();
            if (request != null) {
                UObj = request.asset;
            }
            onComplete?.Invoke(this);
            request = null;
            onComplete = null;
        }

        public void SetDone() {
            isDone = true;
        }
    }
}