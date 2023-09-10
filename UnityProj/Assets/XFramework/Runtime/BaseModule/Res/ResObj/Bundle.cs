using UnityEngine;

namespace XFramework {
    public class Bundle : ResObj {

        public AssetBundle bundle;

        public AsyncRequest request;

        public int notLoadedDepCount = 0;

        public override bool IsDone {
            get {
                if (bundle != null) return true;
                return request != null && request.IsDone && notLoadedDepCount == 0;
            }
        }
        public override float Progress {
            get {
                if (bundle != null) return 1f;
                return request != null ? request.Progress : 0f;
            }
        }


        public override void LoadComplete() {
            if (request != null) {
                var t = request as LocalBundleRequest;
                bundle = t?.request.assetBundle;
            }
            CallCompleteHandler();
        }

        public override void OnRelease() {
            bundle?.Unload(true);
            request = null;
        }



        public static Bundle Create(string id) {
            var bundle = ReferencePool.Get<Bundle>();
            bundle.Id = id;
            return bundle;
        }

        public static Bundle Create(string id,AssetBundle assetBundle) {
            var bundle = ReferencePool.Get<Bundle>();
            bundle.Id = id;
            bundle.bundle = assetBundle;
            return bundle;
        }

        public static Bundle Create(string id,AsyncRequest request) {
            var bundle = ReferencePool.Get<Bundle>();
            bundle.Id = id;
            bundle.request = request;
            return bundle;
        }

        public override void Load() {
            if (request != null) {
                LoadComplete();
            } else {
                bundle = ResUtil.CreateBundle(Id);
            }
        }

        public override void LoadAsync() {
            request = ResUtil.CreateBundleAsync(Id);
        }

        public UnityEngine.Object LoadAsset(string name) {
            if (bundle != null) {
                return bundle.LoadAsset(name);
            }
            return null;
        }

        public AssetBundleRequest LoadAssetAsync(string name) {
            if (bundle != null) return bundle.LoadAssetAsync(name);
            return null;
        }

    }
}
