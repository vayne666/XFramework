using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace XFrame {
    public class EditorLoader : IResLoader {
        public UnityEngine.Object LoadAsset(string assetName) {
            return null;
        }

        public T LoadAsset<T>(string assetName) where T : UnityEngine.Object {
            return null;
        }

        public void LoadAssetAsync(string assetName, Action<UnityEngine.Object> onComplete) {

        }

        public void LoadAssetAsync<T>(string assetName, Action<T> onComplete) where T : UnityEngine.Object {

        }

        public byte[] LoadRawAssets(string assetName) {
            throw new NotImplementedException();
        }

        public void LoadScene(string assetName) {

        }

        public void LoadSceneAsync(string assetName, Action onComplete) {

        }

        public void UnLoadAsset(string assetName) {

        }

        public void UnLoadScene(string assetName) {

        }

        public void Update() {

        }
    }
}