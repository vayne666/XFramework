#if GOOGLE_ANALYTICS
using Firebase.Analytics;
namespace X3rd.Analytics {
    public class GoogleAnalytics : AnalyticsBase {

        public override void Login() {
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLogin);
        }

        public override void LevelStart(string level) {
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelStart,"level_name",level);
        }

        public override void LevelEnd(string level) {
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelEnd,"level_name",level);
        }

        public override void LogEvent(string name,string key,string value) {
            FirebaseAnalytics.LogEvent(name,key,value);
        }


    }
}
#endif