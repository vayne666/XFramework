namespace XFrame {
    public class CommonUtil {

        public static bool IsEditor() {
#if UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }
    }
}
