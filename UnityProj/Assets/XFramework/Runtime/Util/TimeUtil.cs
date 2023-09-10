using System;
namespace XFramework {
    public class TimeUtil {

        public static readonly DateTime UtcOriginDateTime = new(1970,1,1,0,0,0,0);
        public static readonly DateTime OriginDateTime = TimeZone.CurrentTimeZone.ToLocalTime(UtcOriginDateTime);


        public static long Time => (long)(DateTime.Now - OriginDateTime).TotalSeconds;
        public static long UtcTime => (long)(DateTime.UtcNow - UtcOriginDateTime).TotalSeconds;
        public static long TimeMs => (long)(DateTime.Now - OriginDateTime).TotalMilliseconds;
        public static long UtcTimeMs => (long)(DateTime.UtcNow - UtcOriginDateTime).TotalMilliseconds;

    }
}
