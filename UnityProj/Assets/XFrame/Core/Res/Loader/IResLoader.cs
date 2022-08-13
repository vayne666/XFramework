using System;
using UnityEngine;

namespace XFrame {
    public interface IResLoader {
        void Init();
        void Tick();
        UnityEngine.Object LoadAsset(string assetName);
        T LoadAsset<T>(string assetName) where T : UnityEngine.Object;
        void LoadAssetAsync(string assetName, Action<UnityEngine.Object> onComplete);
        void LoadAssetAsync<T>(string assetName, Action<T> onComplete) where T : UnityEngine.Object;
        void UnLoadAsset(string assetName);

        void LoadScene(string assetName);
        void LoadSceneAsync(string assetName, Action onComplete);

        void UnLoadScene(string assetName);

        byte[] LoadRawAssets(string assetName);
    }
}