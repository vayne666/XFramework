using UnityEngine;

namespace XFramework {
    public class LocalBundleRequest : AsyncRequest {

        public AssetBundleCreateRequest request;
        public override bool IsDone => request != null && request.isDone;
        public override float Progress => request != null ? request.progress : 0f;


    }
}
