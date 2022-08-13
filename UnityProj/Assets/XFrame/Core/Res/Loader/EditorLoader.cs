#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.Assertions;

namespace XFrame {
    public class EditorLoader : IResLoader {
        private string rootPath;
        private readonly Queue<Action> asyncAssets = new Queue<Action>();

        public void Init() {
            rootPath = GameConfig.Instance.resRootPath;
        }

        public UnityEngine.Object LoadAsset(string assetName) {
            var path = GetPath(assetName);
            var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
            Assert.IsNotNull(obj, $"not find file{path}");
            return obj;
        }

        public T LoadAsset<T>(string assetName) where T : UnityEngine.Object {
            var obj = LoadAsset(assetName);
            if (obj != null) return obj as T;
            return null;
        }

        public void LoadAssetAsync(string assetName, Action<UnityEngine.Object> onComplete) {
            asyncAssets.Enqueue(() => {
                var obj = LoadAsset(assetName);
                onComplete?.Invoke(obj);
            });
        }

        public void LoadAssetAsync<T>(string assetName, Action<T> onComplete) where T : UnityEngine.Object {
            asyncAssets.Enqueue(() => {
                var obj = LoadAsset(assetName);
            });
        }

        public byte[] LoadRawAssets(string assetName) {
            var path = GetPath(assetName);
            var bytes = XFrame.FileUtil.ReadAllBytes(path);
            Assert.IsNotNull(bytes, $"not find file{path}");
            return bytes;
        }

        public void LoadScene(string assetName) { }

        public void LoadSceneAsync(string assetName, Action onComplete) { }

        public void UnLoadAsset(string assetName) { }

        public void UnLoadScene(string assetName) { }

        public void Tick() {
            if (asyncAssets.Count <= 0) return;
            while (asyncAssets.Count > 0) {
                asyncAssets.Dequeue().Invoke();
            }
        }

        private string GetPath(string path) {
            return rootPath + path;
        }
    }
}
#endif