using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Assertions;

namespace XFrame {
    public class RuntimeLoader : IResLoader {
        private IResManifest manifest;
        private readonly Dictionary<string, Asset> assets = new Dictionary<string, Asset>();
        private readonly List<Asset> loadingAssets = new List<Asset>();

        private readonly Dictionary<string, Bundle> bundles = new Dictionary<string, Bundle>();
        private readonly List<Bundle> loadingBundles = new List<Bundle>();
        private readonly Queue<Bundle> unloadBundles = new Queue<Bundle>();

        public void Init() { }

        public UnityEngine.Object LoadAsset(string assetName) {
            Asset asset = null;
            if (assets.TryGetValue(assetName, out asset)) {
                asset.Retain();
                if (asset.Status == ResStatus.Loading) { }
            } else { }

            return asset.UObj;
        }

        public T LoadAsset<T>(string assetName) where T : UnityEngine.Object {
            var asset = LoadAsset(assetName);
            if (asset != null) return asset as T;
            return null;
        }

        public void LoadAssetAsync(string assetName, Action<UnityEngine.Object> onComplete) { }

        public void LoadAssetAsync<T>(string assetName, Action<T> onComplete) where T : UnityEngine.Object { }

        public byte[] LoadRawAssets(string assetName) {
            throw new NotImplementedException();
        }

        public void LoadScene(string assetName) { }

        public void LoadSceneAsync(string assetName, Action onComplete) { }

        public void UnLoadAsset(string assetName) { }

        public void UnLoadScene(string assetName) {
            //System.IO.File.ReadAllBytesAsync("", System.Threading.CancellationToken token)
        }

        public void Tick() { }

        private string GetBundleName(string assetName) {
            return manifest.GetBundleNameByAssetName(assetName);
        }

        private Asset LoadAssets(string assetName) {
            return null;
            // if (assets.TryGetValue(assetName, out var asset)) {
            //     asset.Retain();
            //     if (asset.Status == ResStatus.Loading) {
            //         var bundleName = GetBundleName(assetName);
            //         var bundle = LoadBundle(bundleName);
            //         bundle?.LoadComplete();
            //         if (bundle != null) asset.Init(bundle.LoadAsset(assetName));
            //     }
            // } else {
            //     var bundleName = GetBundleName(assetName);
            //     var bundle = LoadBundle(bundleName);
            //     asset = ObjectPool.Get<Asset>();
            //     asset.Init(bundle.LoadAsset(assetName));
            //     asset.Retain();
            //     assets.Add(assetName, asset);
            // }
            //
            // return asset;
        }


        #region Bundle

        private Bundle LoadBundle(string bundleName) {
            return null;
        }

        private Bundle LoadBundleAsync(string bundleName) {
            return null;
        }

        #endregion
    }
}