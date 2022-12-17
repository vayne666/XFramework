using System;
using UnityEngine;

namespace XFrame {
    internal class AssetV2 : ResObjV2 {

        public UnityEngine.Object Uobj { get; private set; }
        AssetBundleRequest request;
        public AssetV2 Init(string assetName, UnityEngine.Object obj) {
            this.assetName = assetName;
            Uobj = obj;
            return this;
        }

        public AssetV2 Init(string assetName, AssetBundleRequest request) {
            this.assetName = assetName;
            this.request = request;
            return this;
        }


        public override void OnClear() {
            base.OnClear();
        }
    }
}
