using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {
    internal class Asset : ResObj {
        public static bool IsUnloadUObj = false;
        public Bundle bundle;
        public UnityEngine.Object UObj;
        public AssetBundleRequest request;
        public override bool IsDone {
            get {
                if (UObj != null) return true;
                return request != null && request.isDone;
            }
        }

        public override float Progress {
            get {
                if (UObj != null) return 1f;
                return request != null ? request.progress : 0f;
            }
        }



        public override void LoadComplete() {
            base.LoadComplete();
            if (request != null && request.isDone) {
                UObj = request.asset;
            }
            CallCompleteHandler();
        }

        public override void Load() {
            if (bundle != null) {
                UObj = ResUtil.LoadAsset(bundle,Id);
            }
        }

        public override void LoadAsync() {
            base.LoadAsync();
            request = ResUtil.LoadAssetAsync(bundle,Id);
        }

        public override void OnRelease() {
            bundle = null;
            request = null;
            if (IsUnloadUObj && UObj != null) {
                Resources.UnloadAsset(UObj);
            }
            UObj = null;
        }

        public static Asset Create(string id) {
            var asset = ReferencePool.Get<Asset>();
            asset.Id = id;
            return asset;
        }

        public static Asset Create(string id,Bundle bundle) {
            var asset = ReferencePool.Get<Asset>();
            asset.Id = id;
            asset.bundle = bundle;
            return asset;
        }

    }
}
