using System;
using System.Collections.Generic;
using System.Linq;

namespace XFramework {

    public partial class RuntimeLoader : IResLoader {
        private ResManifest manifest;

        public void Init() {
            manifest = ResManifest.Ins;
        }

        public UnityEngine.Object Load(string name) {
            return LoadAsset(name);
        }

        public T Load<T>(string name) where T : UnityEngine.Object {
            return LoadAsset(name) as T;
        }

        public void LoadAsync(string assetName,Action<UnityEngine.Object> onComplete) {
            LoadAssetAsync(assetName,onComplete);
        }

        public void LoadAsync<T>(string assetName,Action<T> onComplete) where T : UnityEngine.Object {
            LoadAssetAsync(assetName,(t) => {
                onComplete?.Invoke(t as T);
            });
        }

        public void UnLoad(string assetName) {
            UnLoadAsset(assetName);
        }

        public byte[] LoadRawAsset(string assetName) {
            return ResUtil.LoadRawAsset(assetName);
        }

        public void LoadRawAssetAsync(string assetName,Action<byte[]> onComplete) {
        }

        public void LoadScene(string assetName) {
            LoadBundle(assetName);
        }

        public void LoadSceneAsync(string assetName,Action onComplete) {
            LoadBundleAsync(assetName,(t) => {
                onComplete?.Invoke();
            });
        }

        public void UnLoadScene(string assetName) {
            UnLoadBundle(assetName);
        }

        public void Tick() {
            TickBundle();
            TickAsset();
        }

        public List<string> GetUseAssets() {
            return allAssets.Keys.ToList();
        }
    }
}