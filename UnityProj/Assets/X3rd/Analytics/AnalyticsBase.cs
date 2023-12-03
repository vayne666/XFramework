using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace X3rd.Analytics {
    public class AnalyticsBase {
        public const string EventCommon = "custom_common_event";

        public void LogCommon(string key,string value) {
            LogEvent(EventCommon,key,value);
        }
        public virtual void Login() { }

        public virtual void LevelStart(string level) { }

        public virtual void LevelEnd(string level) { }

        public virtual void LogEvent(string name,string key,string value) { }
    }
}
