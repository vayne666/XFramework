using System;
namespace XFrame {

    public enum ResStatusV2 {
        None,
        Loading,
        Loaded,
        Unload,
    }

    public delegate ResObjV2 ResHandler();
    public class ResObjV2 : IClear {

        public ResStatusV2 ResStatus { get; protected set; }
        public int RefCount { get; private set; }
        public string assetName;
        public event ResHandler onLoadComplete;


        public void Clear() {
            assetName = string.Empty;
            ResStatus = ResStatusV2.None;
            OnClear();
        }

        public virtual void OnClear() { }


        public void Retain() {
            RefCount++;
        }

        public void Release() {
            RefCount--;
        }
    }
}
