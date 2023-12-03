
using System;

namespace X3rd.Ads {
    public class AdsBase {
        public int MinTime { get; set; } = 3;
        public Action<Object> OnPlayComplete;
        public Action<Object> OnInitComplete;
        public float StartPlayTime;
        private System.Object userData;

        public virtual void Init() { }
        public virtual void Preload() { }
        public virtual void PlayRewardAds(System.Object data) {
            userData = data;
        }

        public void CheckReward() {
            if (ThirdManager.Time - StartPlayTime >= MinTime) {
                OnPlayComplete?.Invoke(userData);
            }
        }

    }
}