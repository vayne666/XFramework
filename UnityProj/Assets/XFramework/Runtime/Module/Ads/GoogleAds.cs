using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;


namespace XFramework {
    /// <summary>
    /// https://developers.google.com/admob/unity/rewarded?hl=zh-cn
    /// https://apps.admob.com/v2/home
    /// </summary>
    public class GoogleAds {
        private AppOpenAd appOpenAd;
        private RewardedAd rewardedAd;
        public void ShowOpenAd(string id) {
            if (appOpenAd != null) {
                appOpenAd.Destroy();
            }
            var adRequest = new AdRequest();
            AppOpenAd.Load(id,adRequest,OnOpenAd);
        }

        //Action<AppOpenAd,LoadAdError>
        private void OnOpenAd(AppOpenAd ad,LoadAdError error) {
            if (ad == null || error != null) {
                XLog.Error("Load OpenAd Failed");
                return;
            }
            appOpenAd = ad;

        }


        public void ShowRewardedAd(string id) {
            if (rewardedAd != null && rewardedAd.CanShowAd()) {
                rewardedAd.Destroy();
            }
            var req = new AdRequest();
            RewardedAd.Load(id,req,OnRewardAd);
        }

        private void OnRewardAd(RewardedAd ad,LoadAdError error) {
            if (ad == null || error != null) {
                XLog.Error($"ShowRewardedAd Failed:{error?.GetMessage()}");
                return;
            }
            rewardedAd = ad;

        }
    }
}
