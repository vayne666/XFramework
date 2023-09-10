using System;
namespace XFramework {
    public abstract class ResObj : IReference {

        public string Id { get; set; }

        protected bool isDone;

        public abstract bool IsDone { get; }

        public abstract float Progress { get; }

        public bool IsAlway { get; set; }

        public int RefCount { get; set; }

        XEvent<ResObj> onComplete;

        public void AddCompleteHandler(Action<ResObj> complete) {
            onComplete ??= new XEvent<ResObj>(1);
            onComplete += complete;
        }

        public void RemoveCompleteHandler(Action<ResObj> request) {
            onComplete -= request;
        }


        public virtual void Load() {

        }

        public virtual void LoadAsync() {

        }


        public virtual void LoadComplete() {

        }

        protected void CallCompleteHandler() {
            onComplete?.Invoke(this);
            onComplete?.RemoveAll();
        }


        public void Release() {
            onComplete?.RemoveAll();
            OnRelease();
        }

        public virtual void OnRelease() {

        }

        public void Retain() {
            RefCount++;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>isUnload</returns>
        public bool Free() {
            if (IsAlway) return false;
            RefCount--;
            return RefCount <= 0;
        }
    }
}
