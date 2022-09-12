using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {
    public class AssetManager : IResLoader, ILog {
        public string Tag => "AssetManager";
        private readonly IResManifest manifest;

        private static int FrameUnLoadMaxCount = 10; //每帧最大卸载个数
        private static int FrameLoadMaxCount = 5; //每帧最大加载个数
        private readonly Dictionary<string, Asset> allAsset = new Dictionary<string, Asset>();
        private readonly List<Asset> loadingAsset = new List<Asset>();
        private readonly Queue<Asset> loadedAsync = new Queue<Asset>();

        private readonly Dictionary<string, Bundle> allBundle = new Dictionary<string, Bundle>(); //全部已经加载的bundle，包括加载完成和加载中
        readonly List<Bundle> loadingBundle = new List<Bundle>();
        private readonly List<Bundle> unLoadBundle = new List<Bundle
            >();

        public void Init() {

        }

        public void Tick() {
            AssetUpdate();
            BundleUpdate();
        }

        public UnityEngine.Object LoadAsset(string assetName) {
            return LoadUObj(assetName);
        }

        public T LoadAsset<T>(string assetName) where T : UnityEngine.Object {
            var obj = LoadUObj(assetName);
            return obj != null ? (T)obj : null;
        }

        public void LoadAssetAsync(string assetName, Action<UnityEngine.Object> onComplete) {
            LoadUObjAsync(assetName, onComplete);
        }

        public void LoadAssetAsync<T>(string assetName, Action<T> onComplete) where T : UnityEngine.Object {
            LoadUObjAsync(assetName, (obj) => {
                onComplete?.Invoke(obj as T);
            });
        }

        public void UnLoadAsset(string assetName) {
            UnLoadUObj(assetName);
        }

        public void LoadScene(string assetName) {
            LoadUObj(assetName, false);
        }

        public void LoadSceneAsync(string assetName, Action onComplete) {
            LoadUObjAsync(assetName, (t) => {
                onComplete?.Invoke();
            }, false);
        }

        public void UnLoadScene(string assetName) {
            UnLoadUObj(assetName);
        }

        public byte[] LoadRawAssets(string assetName) {
            return null;
        }


        #region Assets

        public UnityEngine.Object LoadUObj(string assetPath, bool isLoadObj = true, bool isAlway = false) {
            Asset asset = null;
            if (allAsset.TryGetValue(assetPath, out asset)) {
                asset.Retain();
                //有可能是在异步加载中
                if (loadingAsset.Contains(asset)) {
                    if (asset.request == null) {
                        //AB还没加完 直接同步拿
                        var bundle = LoadBundle(assetPath);
                        if (bundle == null) return null;
                        asset.UObj = isLoadObj ? bundle.LoadAsset(assetPath) : null;
                    }

                    asset.LoadOnComplete(); //之前异步的，也需要回调
                }
            } else {
                asset = ObjectPool.Get<Asset>();
                asset.SetAssetName(assetPath);
                asset.Retain();
                var ab = LoadBundle(assetPath);
                if (ab == null) return null;
                asset.UObj = isLoadObj ? ab.LoadAsset(assetPath) : null;
                allAsset.Add(assetPath, asset);
            }

            asset.IsAlway = isAlway;
            return asset.UObj;
        }

        public void LoadUObjAsync(string assetPath, Action<UnityEngine.Object> onComplete, bool isLoadObj = true, bool isAlway = false) {
            Asset asset = null;
            if (allAsset.TryGetValue(assetPath, out asset)) {
                if (loadingAsset.Contains(asset)) {
                    //loading
                    asset.AddCompleteCallBack((t) => {
                        if (t is Asset temp) onComplete?.Invoke(temp.UObj);
                    });
                } else {
                    loadedAsync.Enqueue(asset); //异步加载如果加载完成，也要等到下一帧再去回调完成
                }
            } else {
                asset = ObjectPool.Get<Asset>();
                asset.IsAlway = isAlway;
                asset.SetAssetName(assetPath);
                asset.Retain();
                asset.AddCompleteCallBack((t) => {
                    if (t is Asset temp) onComplete?.Invoke(temp.UObj);
                });
                LoadBundleAsync(assetPath, (t) => {
                    if (isLoadObj) {
                        asset.request = (t as Bundle)?.LoadAssetAsync(assetPath);
                    } else {
                        asset.request = null;
                        asset.SetDone();
                    }
                });
                allAsset.Add(assetPath, asset);
                loadingAsset.Add(asset);
            }
        }

        public void UnLoadUObj(string assetName) {
            if (allAsset.TryGetValue(assetName, out var asset)) {
                if (asset.IsAlway) {
                    return;
                }

                asset.Release();
                if (asset.RefCount == 0) {
                    allAsset.Remove(assetName);
                    ObjectPool.Return(asset);
                    UnLoadBundle(assetName);
                    //需要卸载了   asset 不做队列卸载 bundle来做
                }
            }
        }

        public void SetAlway(string assetName) {
            if (allAsset.TryGetValue(assetName, out var asset)) {
                asset.IsAlway = true;
            }
        }


        private void AssetUpdate() {
            AssetLoadingUpdate();
            AssetLoadedAsyncUpdate();
        }

        private void AssetLoadingUpdate() {
            if (loadingAsset.Count == 0) return;
            for (int i = 0; i < loadingAsset.Count; i++) {
                var item = loadingAsset[i];
                //if (item.request != null && item.IsDone)
                if (item.IsDone) {
                    //加载完成了
                    item.LoadOnComplete();
                    loadingAsset.Remove(item);
                    i--;
                }
            }
        }

        private void AssetLoadedAsyncUpdate() {
            if (loadedAsync.Count == 0) return;
            while (loadedAsync.Count > 0) {
                loadedAsync.Dequeue().CallCompleteCallBack();
            }
        }

        #endregion

        #region Bundle

        //==================Bundle=====================

        private Bundle LoadBundle(string assetName) {
            var bundleName = manifest.GetBundleNameByAssetName(assetName);
            if (string.IsNullOrEmpty(bundleName)) {
                XLog.LogError("不存在该AB=>>" + bundleName);
                return null;
            }

            return _LoadBundle(bundleName);
        }

        private Bundle _LoadBundle(string bundleName) {
            //XLog.LogCyan($"Start LoadBundle: {bundleName}");
            Bundle bundle = null;
            if (allBundle.TryGetValue(bundleName, out bundle)) {
                //loading中
                if (loadingBundle.Contains(bundle)) {
                    bundle.Retain();
                    foreach (var item in bundle.depends) {
                        _LoadBundle(item.AssetName);
                    }

                    BundleLoadComplete(bundle);
                } else {
                    //准备卸载或者加载完成  直接增加引用技术
                    BundleRetain(bundle);
                }
            } else {
                //第一次加载
                bundle = ObjectPool.Get<Bundle>();
                bundle.SetAssetName(bundleName);
                bundle.Retain();
                var depends = manifest.GetDependenciesByBundleName(bundleName);
                if (depends != null && depends.Length > 0) {
                    foreach (var item in depends) {
                        var temp = _LoadBundle(item);
                        bundle.depends.Add(temp);
                    }
                }

                bundle.Load();
                allBundle.Add(bundleName, bundle);
            }

            return bundle;
        }

        private void LoadBundleAsync(string assetName, Action<ResObj> onComplete) {
            var bundleName = manifest.GetBundleNameByAssetName(assetName);
            if (string.IsNullOrEmpty(bundleName)) {
                Debug.LogError("不存在该AB=>>" + bundleName);
                return;
            }

            _LoadBundleAsync(bundleName, onComplete);
        }

        private Bundle _LoadBundleAsync(string bundleName, Action<ResObj> onComplete) {
            //Debug.Log($"Start LoadBundleAsync: {bundleName}");
            Bundle bundle = null;
            if (allBundle.TryGetValue(bundleName, out bundle)) {
                BundleRetain(bundle);
                //准备卸载了
                if (loadingBundle.Contains(bundle)) {
                    BundleRetain(bundle);
                    bundle.AddCompleteCallBack(onComplete);
                } else {
                    //卸载中已经加载完成 直接增加引用，回调即可 卸载队列卸载的时候回再次检测引用，不为0将取消卸载
                    onComplete?.Invoke(bundle);
                }
            } else {
                //没有加载过
                bundle = ObjectPool.Get<Bundle>();
                bundle.SetAssetName(bundleName);
                bundle.Retain();
                bundle.AddCompleteCallBack(onComplete);
                string[] depend = manifest.GetDependenciesByBundleName(bundleName);
                if (depend != null && depend.Length > 0) {
                    bundle.depenCount = depend.Length; //依赖数
                    foreach (var item in depend) {
                        var temp = _LoadBundleAsync(item, (t) => { bundle.depenCount--; });
                        bundle.depends.Add(temp);
                    }
                }

                bundle.LoadAsync();

                allBundle.Add(bundleName, bundle);
                loadingBundle.Add(bundle);
            }

            return bundle;
        }

        private void UnLoadBundle(string assetName) {
            var bundleName = manifest.GetBundleNameByAssetName(assetName);

            bundleName = bundleName.ToLower();
            if (!allBundle.ContainsKey(bundleName)) return;
            _UnLoadBundle(bundleName);
        }

        private void _UnLoadBundle(string bundleName) {
            var bundle = allBundle[bundleName];
            if (unLoadBundle.Contains(bundle)) return;
            _UnLoadBundle(bundle);
        }

        private void _UnLoadBundle(Bundle bundle) {
            if (bundle.IsAlway) return;
            if (unLoadBundle.Contains(bundle)) return;
            bundle.Release();
            //引用计数为0加入卸载队列
            if (bundle.RefCount == 0) {
                //Debug.Log($"unload bundle:{bundle.Uid}");
                unLoadBundle.Add(bundle);
            }

            foreach (var item in bundle.depends) {
                _UnLoadBundle(item);
            }
        }

        private void BundleLoadComplete(Bundle obj) {
            //Debug.Log($"bundle load complete: {obj.Uid}");
            if (loadingBundle.Contains(obj)) {
                loadingBundle.Remove(obj);
            }

            obj.LoadOnComplete();
        }

        private void BundleRetain(Bundle bundle) {
            bundle.Retain();
            foreach (var item in bundle.depends) {
                BundleRetain(item);
            }
        }

        private void BundleUpdate() {
            BundleLoadingUpdate();
            BundleUnLoadUpdate();
        }

        private void BundleLoadingUpdate() {
            if (loadingBundle.Count == 0) return;
            for (int i = 0; i < loadingBundle.Count; i++) {
                var item = loadingBundle[i];
                if (item.depenCount == 0 && item.IsDone) {
                    BundleLoadComplete(item);
                    i--;
                }
            }
        }

        private void BundleUnLoadUpdate() {
            if (unLoadBundle.Count == 0) return;
            int len = unLoadBundle.Count > FrameUnLoadMaxCount ? FrameUnLoadMaxCount : unLoadBundle.Count;
            for (int i = 0; i < len; i++) {
                var item = unLoadBundle[i];
                //准备卸载，引用为0才卸载
                if (item.RefCount == 0) {
                    item.UnLoad();
                    unLoadBundle.Remove(item);
                    allBundle.Remove(item.AssetName);
                    ObjectPool.Return(item);
                } else {
                    //引用计数又增加，不需要卸载了
                    unLoadBundle.Remove(item);
                }

                i--;
                len--;
            }
        }



        #endregion



    }
}
