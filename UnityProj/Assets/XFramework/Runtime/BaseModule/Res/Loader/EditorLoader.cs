#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine.Assertions;

namespace XFramework {
    public class EditorLoader : IResLoader {
        private string rootPath;
        Dictionary<string,bool> allAsset = new();
        private readonly Queue<Action> asyncAssets = new Queue<Action>();

        public void Init() {
            rootPath = AppConst.ResRootPath;
        }

        public UnityEngine.Object Load(string assetName) {
            allAsset[assetName] = true;
            var path = GetPath(assetName);
            var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
            return obj;
        }

        public T Load<T>(string assetName) where T : UnityEngine.Object {
            allAsset[assetName] = true;
            var obj = Load(assetName);
            if (obj != null) return obj as T;
            return null;
        }

        public void LoadAsync(string assetName,Action<UnityEngine.Object> onComplete) {
            allAsset[assetName] = true;
            asyncAssets.Enqueue(() => {
                var obj = Load(assetName);
                onComplete?.Invoke(obj);
            });
        }

        public void LoadAsync<T>(string assetName,Action<T> onComplete) where T : UnityEngine.Object {
            allAsset[assetName] = true;
            asyncAssets.Enqueue(() => {
                var obj = Load(assetName);
                onComplete?.Invoke(obj as T);
            });
        }

        public byte[] LoadRawAsset(string assetName) {
            var path = GetPath(assetName);
            var bytes = XFramework.XFileUtil.ReadAllBytes(path);
            Assert.IsNotNull(bytes,$"not find file{path}");
            return bytes;
        }

        public void LoadScene(string assetName) {
            allAsset[assetName] = true;
        }

        public void LoadSceneAsync(string assetName,Action onComplete) {
            allAsset[assetName] = true;
        }

        public void UnLoad(string assetName) {
            allAsset.Remove(assetName);
        }

        public void UnLoadScene(string assetName) {
            allAsset.Remove(assetName);
        }

        public void Tick() {
            if (asyncAssets.Count <= 0) return;
            while (asyncAssets.Count > 0) {
                asyncAssets.Dequeue().Invoke();
            }
        }

        private string GetPath(string path) {
            return rootPath + path;
        }

        public void LoadRawAssetAsync(string assetName,Action<byte[]> onComplete) {

        }

        public List<string> GetUseAssets() {
            return allAsset.Keys.ToList();
        }
    }
}
#endif