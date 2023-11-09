using Firebase.Analytics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace X3rd {
    public class GoogleAnalytics {

        public const string EventCommon = "custom_common_event";
        public void Login() {
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLogin);
        }

        public void LevelStart(string level) {
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelStart,"level_name",level);
        }

        public void LevelEnd(string level) {
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelEnd,"level_name",level);
        }

        public void LogCommon(string key,string value) {
            LogEvent(EventCommon,key,value);
        }

        public void LogEvent(string name,string key,string value) {
            FirebaseAnalytics.LogEvent(name,key,value);
        }


    }
}
