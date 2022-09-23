using UnityEngine;
namespace XFrame {
    public class NativeHelp {


        public static Rect GetSafeArea() {
#if UNITY_ANDROID
            return Screen.safeArea;
#else
            return Screen.safeArea;
#endif

        }

    }
}
