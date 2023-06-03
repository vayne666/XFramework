using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace XFrame {
    public class ResManagerV3 : IResLoader3 {
        public void Init() {
            throw new NotImplementedException();
        }

        public UnityEngine.Object LoadAsset(string assetName) {
            throw new NotImplementedException();
        }

        public T LoadAsset<T>(string assetName) where T : UnityEngine.Object {
            throw new NotImplementedException();
        }

        public long LoadAssetAsync(string assetName, Action<UnityEngine.Object> onComplete) {
            throw new NotImplementedException();
        }

        public long LoadAssetAsync<T>(string assetName, Action<T> onComplete) where T : UnityEngine.Object {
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
    }
}
