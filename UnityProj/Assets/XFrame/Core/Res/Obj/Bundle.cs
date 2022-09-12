using System;
using System.Collections.Generic;
using UnityEngine;
namespace XFrame {
    public class Bundle : ResObj {


        private AssetBundle assetBundle;

        private AssetBundleCreateRequest request;
        public override bool IsDone => request.isDone;

        public override float Progress => request == null ? 0 : request.progress;

        public int depenCount;

        public readonly List<Bundle> depends = new List<Bundle>();

        public override void OnClear() {
            assetBundle = null;
            request = null;
            depenCount = 0;
            depends.Clear();
        }

        public override void LoadOnComplete() {
            base.LoadOnComplete();
            assetBundle = request.assetBundle; //如果在异步加载过程中调用，回直接同步返回结果
            onComplete?.Invoke(this);
            request = null;
            onComplete = null;
        }


        public override void Load() {
            base.Load();
            if (request != null)
                assetBundle = request.assetBundle;
            else
                assetBundle = BundleCreator.CreateBundle(AssetName);
        }

        public override void LoadAsync() {
            base.LoadAsync();
            request = BundleCreator.CreateBundleAsync(AssetName);
        }

        public UnityEngine.Object LoadAsset(string assetName) {
            if (assetBundle == null)
                return null;
            return assetBundle.LoadAsset(assetName);
        }

        public AssetBundleRequest LoadAssetAsync(string assetName) {
            return assetBundle == null ? null : assetBundle.LoadAssetAsync(assetName);
        }

        public void UnLoad(bool unloadAllLoadedObjects = true) {
            assetBundle.Unload(unloadAllLoadedObjects);
        }

    }
}