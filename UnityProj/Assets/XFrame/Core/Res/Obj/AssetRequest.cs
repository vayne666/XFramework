using System;
namespace XFrame {
    public class AssetRequest : IResRequest {

        private Asset asset;

        public AssetRequest(Asset asset) {
            this.asset = asset;
        }

        public Action onComplete;
        public void Cancel() {

        }

    }
}
