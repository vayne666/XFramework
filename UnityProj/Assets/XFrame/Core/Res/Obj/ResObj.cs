using System;
using UnityEngine;

namespace XFrame {
    public delegate void OnResLoadComplete(ResObj res);

    public enum ResStatus {
        None = 0,
        Loading,
        Loaded,
        UnloadReady,
        Unload,
    }
    public enum AssetState {
        None,
        Loading,
        Loaded,
        ReadyUnload,
        Unload,
    }
    public abstract class ResObj : IClear {
        public string AssetName { get; private set; }

        protected bool isDone;

        public abstract bool IsDone { get; }

        public abstract float Progress { get; }

        public bool IsAlway { get; set; }

        public int RefCount { get; set; }

        public AssetState AssetState { get; set; }

        protected Action<ResObj> onComplete;


        public ResObj() {
        }

        public virtual void SetAssetName(string name) {
            AssetName = name;
        }


        public void AddCompleteCallBack(Action<ResObj> callBack) {
            onComplete += callBack;
        }

        public void RemoveCompleteCallBack(Action<ResObj> callBack) {
            if (onComplete != null) onComplete -= callBack;
        }

        public void CallCompleteCallBack() {
            onComplete?.Invoke(this);
            onComplete = null;
        }

        public void Retain() {
            RefCount++;
        }

        public void Release() {
            if (IsAlway) return;
            RefCount--;
        }

        public virtual void LoadAsync() {
        }

        public virtual void Load() {
        }

        public virtual void LoadOnComplete() {
        }

        public virtual void Update() {
        }


        public void Clear() {
            AssetName = null;
            RefCount = 0;
            AssetState = AssetState.None;
            onComplete = null;
            isDone = false;
            OnClear();
        }

        public abstract void OnClear();
    }
}