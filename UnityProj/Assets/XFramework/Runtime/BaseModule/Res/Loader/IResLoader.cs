using System;
using System.Collections.Generic;

namespace XFramework {

    public interface IResLoader {

        public void Init();

        public void Tick();

        public UnityEngine.Object Load(string assetName);

        public T Load<T>(string assetName) where T : UnityEngine.Object;

        public void LoadAsync(string assetName,Action<UnityEngine.Object> onComplete);

        public void LoadAsync<T>(string assetName,Action<T> onComplete) where T : UnityEngine.Object;

        public byte[] LoadRawAsset(string assetName);

        public void LoadScene(string assetName);

        public void LoadSceneAsync(string assetName,Action onComplete);

        public void UnLoad(string assetName);

        public void UnLoadScene(string assetName);

        public List<string> GetUseAssets();
    }
}