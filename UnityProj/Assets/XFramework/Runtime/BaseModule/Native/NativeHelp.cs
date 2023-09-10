using UnityEngine;
namespace XFramework {
    public class NativeHelp {


        public static Rect GetSafeArea() {
#if UNITY_ANDROID
            return Screen.safeArea;
#else
            return Screen.safeArea;
#endif

        }


        public static void CopyStr(string str) {

        }


        public static bool CheckPermission(string permission) {

            return false;
        }

        public static void GetPermission(string permission) {
        }

    }
}
