using System.Collections;
using System.Collections.Generic;
using Firebase.Analytics;

namespace X3rd {
    public class ThirdManager {

        private static ThirdManager _ins;
        public static ThirdManager Ins {
            get {
                _ins ??= new ThirdManager();
                return _ins;
            }
        }

        public GoogleAnalytics Analytics;

        public ThirdManager() {
            Analytics = new GoogleAnalytics();
        }



    }
}