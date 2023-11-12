using UnityEngine;

namespace XFramework {

    public class SystemUtil {

        public static NetworkReachability GetCurrentNetwork() {
            return Application.internetReachability;
        }

        public static bool IsNetwork() {
            return GetCurrentNetwork() != NetworkReachability.NotReachable;
        }

        public static bool IsWifi() {
            return GetCurrentNetwork() == NetworkReachability.ReachableViaLocalAreaNetwork;
        }

        public static void GC() {
            System.GC.Collect();
        }

        public static bool IsEditor() {
#if UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }

        public static bool IsMobile() {
            return Application.isMobilePlatform;
        }
    }
}