using System;

namespace X3rd.Ads {
    public class AdsBase {

        public int MinTime { get; set; } = 5;

        public Action<System.Object> OnPlayComplete;
        public Action<System.Object> OnInitComplete;
        public float StartPlayTime;
        private System.Object userData;

        public virtual void Init() {
            Log("Init");
        }
        public virtual void PreloadReward() {
            Log("PreloadReward");
        }
        public virtual void PlayReward(System.Object data) {
            Log("PlayReward");
            userData = data;

        }

        public void CheckReward() {
            if (ThirdManager.Time - StartPlayTime >= MinTime) {
                OnPlayComplete?.Invoke(userData);
            }
        }

        private void Log(string message) {
            UnityEngine.Debug.Log($"Ads:{message}");
        }
    }
}