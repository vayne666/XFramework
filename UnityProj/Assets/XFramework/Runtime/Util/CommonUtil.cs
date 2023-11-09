using System;
using System.Text;

namespace XFramework {

    public class CommonUtil {

        public static bool IsEditor() {
#if UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }

        #region Byte 2 MB

        public static float Byte2Mb(long num) {
            return (float)Math.Round(num / 1024.0f / 1024,2);
        }

        public static float Kb2Mb(ulong num) {
            return (float)Math.Round(num / 1024.0f,2);
        }

        public static float Kb2Mb(long num) {
            return (float)Math.Round(num / 1024.0f,2);
        }
        #endregion

        #region Base64

        public static string EncodeBase64(string str) {
            return EncodeBase64(Encoding.UTF8.GetBytes(str));
        }
        public static string EncodeBase64(byte[] data) {
            return Convert.ToBase64String(data);
        }
        public static string DecodeBase64(string str) {
            return DecodeBase64(Convert.FromBase64String(str));
        }
        public static string DecodeBase64(byte[] data) {
            return Encoding.UTF8.GetString(data);
        }
        #endregion

    }
}