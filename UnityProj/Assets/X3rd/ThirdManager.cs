
using System;
using X3rd.Ads;
using X3rd.Analytics;

namespace X3rd {
    public class ThirdManager {
        public static long Time => DateTimeOffset.Now.ToUnixTimeSeconds();

        private static ThirdManager _ins;
        public static ThirdManager Ins {
            get {
                _ins ??= new ThirdManager();
                return _ins;
            }
        }

        public AnalyticsBase Analytics;

        public AdsBase Ads { get; set; }


        public ThirdManager() {

        }

        public void Init() {
#if GOOGLE_ANALYTICS
            Analytics = new GoogleAnalytics();
#else
            Analytics = new AnalyticsBase();
#endif

#if GOOGLE_ADS
            Ads = new AdmobAds();
#else
            Ads = new AdsBase();
#endif
            Ads.Init();
        }


    }
}