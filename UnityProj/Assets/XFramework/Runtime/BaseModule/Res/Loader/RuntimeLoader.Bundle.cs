using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {
    public partial class RuntimeLoader {

        Dictionary<string,Bundle> allBundles = new();
        List<Bundle> loadingBundles = new();
        List<Bundle> unloadBundels = new();

        private Bundle LoadBundle(string assetName) {
            var bundleName = manifest.GetBundleName(assetName);
            if (string.IsNullOrEmpty(bundleName)) {
                XLog.Error($"Not Find Bundle:{bundleName},assetNmae:{assetName}");
                return null;
            }
            return LoadBunleInternal(bundleName);
        }

        private Bundle LoadBunleInternal(string name) {
            XLog.Info($"LoadBunleInternal Name:{name}");
            if (allBundles.TryGetValue(name,out Bundle bundle)) {
                if (!bundle.IsDone) {
                    LoadDependencies(name);
                    bundle.LoadComplete();
                    RemoveLoadingBundle(bundle);
                }
            } else {
                LoadDependencies(name);
                bundle = Bundle.Create(name);
                bundle.Load();
                allBundles[name] = bundle;
            }
            bundle?.Retain();
            return bundle;
        }

        private void LoadDependencies(string name) {
            var deps = manifest.GetDependencies(name);
            if (deps != null) {
                foreach (var item in deps) {
                    LoadBunleInternal(item);
                }
            }
        }

        private void LoadBundleAsync(string assetName,Action<ResObj> onComplete) {
            var bundleName = manifest.GetBundleName(assetName);
            if (string.IsNullOrEmpty(bundleName)) {
                XLog.Error($"Not Find Bundle:{bundleName},assetNmae:{assetName}");
                onComplete?.Invoke(null);
                return;
            }
            LoadBundleAsyncInternal(bundleName,onComplete);
        }

        private void LoadBundleAsyncInternal(string name,Action<ResObj> onComplete) {
            XLog.Info($"LoadBundleAsyncInternal Name:{name}");
            if (allBundles.TryGetValue(name,out Bundle bundle)) {
                BundleRetain(name);
                if (bundle.IsDone) {
                    onComplete?.Invoke(bundle);
                } else {
                    bundle.AddCompleteHandler(onComplete);
                }
            } else {
                bundle = Bundle.Create(name);
                bundle.AddCompleteHandler(onComplete);
                bundle.Retain();

                string[] depend = manifest.GetDependencies(name);
                if (depend != null) {
                    bundle.notLoadedDepCount = depend.Length; //依赖数
                    foreach (var item in depend) {
                        LoadBundleAsyncInternal(item,(t) => { bundle.notLoadedDepCount--; });
                    }
                }
                bundle.LoadAsync();
                allBundles.Add(name,bundle);
                loadingBundles.Add(bundle);
            }
        }

        private void BundleRetain(string name) {
            var deps = manifest.GetDependencies(name);
            if (deps != null) {
                foreach (var item in deps) {
                    BundleRetain(item);
                }
            }
            if (allBundles.TryGetValue(name,out var bunle)) {
                bunle.Retain();
            }
        }
        private void RemoveLoadingBundle(Bundle bundle) {
            loadingBundles.Remove(bundle);
        }

        private void UnLoadBundle(string assetName) {

            var bundleName = manifest.GetBundleName(assetName);
            if (string.IsNullOrEmpty(bundleName)) {
                XLog.Error($"Not Find Bundle:{bundleName},assetNmae:{assetName}");
                return;
            }
            UnLoadBundleInternal(bundleName);
        }

        private void UnLoadBundleInternal(string name) {
            XLog.Info($"UnLoadBundleInternal Name:{name}");
            if (allBundles.TryGetValue(name,out var bundle)) {
                if (bundle.Free()) {
                    unloadBundels.Add(bundle);
                }
                var deps = manifest.GetDependencies(name);
                if (deps != null) {
                    foreach (var item in deps) {
                        UnLoadBundleInternal(item);
                    }
                }
            }
        }

        private void TickBundle() {
            BundleLoadingUpdate();
            BundleUnLoadUpdate();
        }

        private void BundleLoadingUpdate() {
            if (loadingBundles.Count == 0) return;
            for (int i = 0; i < loadingBundles.Count; i++) {
                var item = loadingBundles[i];
                if (item.IsDone) {
                    loadingBundles.RemoveAt(i);
                    item.LoadComplete();
                    i--;
                }
            }
        }

        private void BundleUnLoadUpdate() {
            if (unloadBundels.Count == 0) return;
            for (int i = 0; i < unloadBundels.Count; i++) {
                var item = unloadBundels[i];
                unloadBundels.RemoveAt(i);
                if (item.RefCount <= 0) {
                    allBundles.Remove(item.Id);
                    ReferencePool.Return(item);
                    i--;
                }
            }


        }
    }
}
