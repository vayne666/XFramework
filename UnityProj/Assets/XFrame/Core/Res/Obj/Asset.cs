using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace XFrame {
    public class Asset : ResObj {
        public override bool IsDone => bundleRequest?.isDone ?? false;
        public override float Progress => bundleRequest?.progress ?? 0;
        public Object UObj { get; private set; }
        private AssetBundleRequest bundleRequest;
        private Bundle bundle;

        public void Init(Bundle bundle) {
            this.bundle = bundle;
        }

        public void Init(AssetBundleRequest request) {
            bundleRequest = request;
            Status = ResStatus.Loading;
        }

        public override void Load() {
            base.Load();
            UObj = bundle?.LoadAsset(assetName);
        }

        public override void LoadAsync() {
            base.LoadAsync();
            bundleRequest = bundle?.LoadAssetAsync(assetName);
            Status = ResStatus.Loading;
        }

        public bool Tick() {
            if (IsDone && Status != ResStatus.Loaded) {
                LoadComplete();
            }

            return IsDone;
        }

        public override void Clear() {
            
        }
    }
}