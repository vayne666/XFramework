using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XFrame {
    public class ResManagerV2 : IResLoader {
        IResManifest manifest;
        public void Init() {

        }

        public UnityEngine.Object LoadAsset(string assetName) {
            throw new NotImplementedException();
        }

        public T LoadAsset<T>(string assetName) where T : UnityEngine.Object {
            throw new NotImplementedException();
        }

        public void LoadAssetAsync(string assetName, Action<UnityEngine.Object> onComplete) {
            throw new NotImplementedException();
        }

        public void LoadAssetAsync<T>(string assetName, Action<T> onComplete) where T : UnityEngine.Object {
            throw new NotImplementedException();
        }

        public byte[] LoadRawAssets(string assetName) {
            throw new NotImplementedException();
        }

        public void LoadScene(string assetName) {
            throw new NotImplementedException();
        }

        public void LoadSceneAsync(string assetName, Action onComplete) {
            throw new NotImplementedException();
        }

        public void Tick() {
            throw new NotImplementedException();
        }

        public void UnLoadAsset(string assetName) {
            throw new NotImplementedException();
        }

        public void UnLoadScene(string assetName) {
            throw new NotImplementedException();
        }






        Dictionary<string, BundleV2> bundles;
        List<BundleV2> unLoadBundles;

        public int FrameUnLoadMax = 1;

        private BundleV2 GetBundle(string bundleName) {
            if (bundles.TryGetValue(bundleName, out BundleV2 bundle)) {
                if (bundle.ResStatus != ResStatusV2.Loaded) {
                    bundle.LoadBundle();
                }
            } else {
                bundle = ObjectPool.Get<BundleV2>().Init(bundleName);
                var dep = manifest.GetDependenciesByBundleName(bundleName);
                if (dep != null) {
                    for (int i = 0; i < dep.Length; i++) {
                        GetBundle(dep[i]);
                    }
                }
            }
            // 存在AB，
            // 存在则对AB及其依赖增加引用计数，直接返回AB
            //不存在AB
            //获取AB依赖，递归加载依赖，然后加载AB，返回AB
            if (bundle != null) {
                bundle.LoadBundle();
            }
            return bundle;
        }

        private BundleV2 GetBundleAsync(string bundleName, ResHandler loadComp) {
            return null;
            //存在AB
            //直接增加引用计数返回
            //不存在AB
            //异步递归加载依赖，返回
        }


        private void BundleLoadComplete(BundleV2 bundle) {

        }

        private void UpdateBundle() {
            if (unLoadBundles.Count > 0) {
                var max = unLoadBundles.Count > FrameUnLoadMax ? FrameUnLoadMax : unLoadBundles.Count;
                for (int i = 0; i < max; i++) {
                    var bundle = unLoadBundles[unLoadBundles.Count];
                    ObjectPool.Return(bundle);
                    unLoadBundles.Remove(bundle);
                }
            }
        }


    }
}
