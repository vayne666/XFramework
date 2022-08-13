using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace XFrame {
    public class Bundle : ResObj {
        private AssetBundleCreateRequest request;

        public override bool IsDone => request?.isDone ?? false;
        public override float Progress => request?.progress ?? 0;
        private AssetBundle bundle;

        public UnityEngine.Object LoadAsset(string name) {
            return bundle == null ? null : bundle.LoadAsset(name);
        }

        public AssetBundleRequest LoadAssetAsync(string name) {
            return bundle == null ? null : bundle.LoadAssetAsync(name);
        }

        public override void Load() {
            base.Load();
        }

        public override void Clear() {
            Status = ResStatus.None;
            assetName = string.Empty;
            request = null;
        }
    }
}