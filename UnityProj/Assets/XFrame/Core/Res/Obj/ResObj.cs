using UnityEngine;

namespace XFrame {
    public delegate void OnLoadComplete(ResObj res);

    public enum ResStatus {
        None,
        Loading,
        Loaded,
        ReadyUnload,
        Unload,
    }

    public abstract class ResObj : IClear {
        public string assetName;
        public abstract bool IsDone { get; }
        public abstract float Progress { get; }
        public int RefCount { get; private set; }

        public ResStatus Status { get; protected set; }
        public event OnLoadComplete OnLoadComplete;
        public bool IsComplete => OnLoadComplete != null;

        public void Retain() {
            RefCount++;
        }

        public bool Release() {
            RefCount--;
            return RefCount <= 0;
        }

        public abstract void Clear();

        public virtual void Load() { }

        public virtual void LoadAsync() {
            
        }

        public virtual void LoadComplete() {
            OnLoadComplete?.Invoke(this);
            OnLoadComplete = null;
            Status = ResStatus.Loaded;
        }
    }
}