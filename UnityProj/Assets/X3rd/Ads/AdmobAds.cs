#if GOOGLE_ADS
using GoogleMobileAds.Api;
namespace X3rd.Ads {

    public class AdmobAds : AdsBase {

        public bool IsTest { get; set; } = false;

        public override void Init() {
            MobileAds.Initialize(InitComplete);
        }

        public void Play() {

        }
        public override void PlayRewardAds(System.Object data) {
            base.PlayRewardAds(data);
        }

        public override void Preload() {

        }

        private void InitComplete(InitializationStatus status) {

            OnInitComplete?.Invoke(null);
        }
    }
}
#endif