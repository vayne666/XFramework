using System;
using UnityEngine;

namespace XFrame {

    public delegate void BundleHandler(BundleV2 bundle);
    public class BundleV2 : ResObjV2 {

        AssetBundle bundle;
        AssetBundleCreateRequest request;
        public BundleHandler onLoadComp;

        public BundleV2 Init(string assetName) {
            this.assetName = assetName;
            return this;
        }

        public void LoadBundle() {
            Retain();
            if (bundle != null) return;
            if (request != null) {
                bundle = request.assetBundle;
            } else {
                bundle = BundleCreator.CreateBundle(assetName);
            }
            OnLoadComplete();
        }

        public void LoadBundleAsync() {
            Retain();
            if (bundle != null || request != null) return;
            request = BundleCreator.CreateBundleAsync(assetName);
            if (request != null) {
                request.completed += BundleLoadComplete;
                ResStatus = ResStatusV2.Loading;
            }

        }

        private void BundleLoadComplete(AsyncOperation obj) {
            request = obj as AssetBundleCreateRequest;
            bundle = request.assetBundle;
        }

        private void OnLoadComplete() {
            ResStatus = ResStatusV2.Loaded;
            onLoadComp?.Invoke(this);
            onLoadComp = null;
        }

        public override void OnClear() {
            if (bundle != null) {
                bundle.Unload(true);
            }
            onLoadComp = null;
        }

    }
}
