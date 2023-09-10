using System;

namespace XFramework {
    public class CommonUtil {

        public static bool IsEditor() {
#if UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }

        public static float Byte2Mb(long num) {
            return (float)Math.Round(num / 1024.0f / 1024,2);
        }

        public static float Kb2Mb(ulong num) {
            return (float)Math.Round(num / 1024.0f,2);
        }

        public static float Kb2Mb(long num) {
            return (float)Math.Round(num / 1024.0f,2);
        }

    }
}
