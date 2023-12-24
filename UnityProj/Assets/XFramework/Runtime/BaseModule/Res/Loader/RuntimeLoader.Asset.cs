using System;
using System.Collections.Generic;

namespace XFramework {

    public class AssetRef : IReference {
        public void Release() {

        }
    }
    public class AssetRef<T> : IReference {
        public T obj;
        public Action<T> onCompelte;

        public void Release() {
            throw new NotImplementedException();
        }
    }

    public partial class RuntimeLoader {
        private Dictionary<string,Asset> allAssets = new();
        private List<Asset> loadingAssets = new();
        private Queue<Asset> loadedAsyncAssets = new();

        private UnityEngine.Object LoadAsset(string assetName) {
            if (!manifest.IsExist(assetName)) {
                XLog.Error($"not Exis Asset:{assetName}");
                return null;
            }
            XLog.Info($"LoadAsset Name:{assetName}");
            if (allAssets.TryGetValue(assetName,out Asset asset)) {
                if (!asset.IsDone) {
                    XLog.Error($"Not loaded complete :{asset}");
                    return null;
                }
            } else {
                var bundle = LoadBundle(assetName);
                asset = Asset.Create(assetName,bundle);
                asset.Load();
            }
            asset.Retain();
            return asset.UObj;
        }

        private void LoadAssetAsync(string assetName,Action<UnityEngine.Object> onComplete) {
            if (!manifest.IsExist(assetName)) {
                XLog.Error($"not Exis Asset:{assetName}");
                onComplete?.Invoke(null);
            }

            XLog.Info($"LoadAssetAsync Name:{assetName}");
            if (allAssets.TryGetValue(assetName,out Asset asset)) {
                asset.AddCompleteHandler((t) => {
                    if (t is Asset temp) onComplete?.Invoke(temp.UObj);
                });
                if (asset.IsDone) {
                    loadedAsyncAssets.Enqueue(asset);
                }
            } else {
                asset = Asset.Create(assetName);
                allAssets[assetName] = asset;
                asset.AddCompleteHandler((t) => {
                    onComplete?.Invoke(((t as Asset)).UObj);
                });
                LoadBundleAsync(assetName,(t) => {
                    if (t != null) {
                        asset.bundle = t as Bundle;
                        asset.LoadAsync();
                    }
                });
                loadingAssets.Add(asset);
            }
            asset.Retain();
        }

        private void UnLoadAsset(string assetName) {
            XLog.Info($"UnLoadAsset Name:{assetName}");
            if (allAssets.TryGetValue(assetName,out var asset)) {
                if (asset.Free()) {
                    allAssets.Remove(assetName);
                    XReferencePool.Return(asset);
                    UnLoadBundle(assetName);
                }
            }
        }

        private void TickAsset() {
            AssetLoadingUpdate();
            AssetLoadedAsyncUpdate();
        }

        private void AssetLoadingUpdate() {
            if (loadingAssets.Count == 0) return;
            for (int i = 0; i < loadingAssets.Count; i++) {
                var item = loadingAssets[i];
                if (item.IsDone) {
                    item.LoadComplete();
                    loadingAssets.RemoveAt(i);
                    i--;
                }
            }
        }

        private void AssetLoadedAsyncUpdate() {
            if (loadedAsyncAssets.Count == 0) return;
            while (loadedAsyncAssets.Count > 0) {
                loadedAsyncAssets.Dequeue().LoadComplete();
            }
        }

        private AssetRef LoadAsset1(string assetName) {
            var assetRef = XReferencePool.Get<AssetRef>();
            return null;
        }
    }
}