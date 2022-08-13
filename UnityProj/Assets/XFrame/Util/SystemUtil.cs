using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
namespace XFrame {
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
    }
}
