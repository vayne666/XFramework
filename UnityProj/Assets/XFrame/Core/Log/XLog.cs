using UnityEngine;

namespace XFrame {
    public enum LogLevel {
        None = 0,
        Info,
        Warning,
        Error,
    }

    public static class XLog {
        private const string LogStr = "<color=#{0}>[{1}]==> {2}</color>";
        private const string LogStr1 = "<color=#{0}>{1}</color>";
        public static LogLevel logLevel = LogLevel.Error;

        public static void LogInfo(this ILog log, string msg) {
            Log(string.Format(LogStr, "00FF00", log.Tag, msg));
        }

        public static void LogWarning(this ILog log, string msg) {
            LogW(string.Format(LogStr, "FFEB04", log.Tag, msg));
        }

        public static void LogError(this ILog log, string msg) {
            LogE(string.Format(LogStr, "FF0000", log.Tag, msg));
        }

        public static void Log(string msg) {
            if (logLevel >= LogLevel.Info) Debug.Log(msg);
        }

        public static void LogW(string msg) {
            if (logLevel >= LogLevel.Warning) Debug.LogWarning(msg);
        }

        public static void LogE(string msg) {
            if (logLevel >= LogLevel.Error) Debug.LogError(msg);
        }

        public static void LogBlue(string msg) {
            Debug.Log(string.Format(LogStr1, "0000FF", msg));
        }

        public static void LogCyan(string msg) {
            Debug.Log(string.Format(LogStr1, "00FFFF", msg));
        }

        public static void EnableLog(bool enable) {
            Debug.unityLogger.logEnabled = enable;
        }
    }
}