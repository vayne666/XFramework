namespace XLog {

    public enum LogLevel {
        None = 0,
        Debug,
        Info,
        Warning,
        Error,
        Fatal,
    }

    public enum Color {
        red,
        green,
        blue,
        white,
        yellow,
        cyan,
        magenta,
        gray,
        grey,
        clear,
    }


    public class XLog {


        private static LogLevel logLevel = LogLevel.Fatal;
        public static LogLevel LogLevel {
            get => logLevel;
            set {
                logLevel = value;
                UnityEngine.Debug.unityLogger.logEnabled = value != LogLevel.None;
            }
        }

        private const string ColorLogStr = "<color={0}>{1}</color>";

        public static void Debug(string msg) {
            if (logLevel >= LogLevel.Debug) {
                UnityEngine.Debug.Log(msg);
            }
        }

        public static void Info(string msg) {
            if (logLevel >= LogLevel.Info) {
                UnityEngine.Debug.Log(msg);
            }
        }

        public static void Info(string msg, Color color) {
            Info(string.Format(ColorLogStr, msg, color));
        }

        public static void Warn(string msg) {
            if (logLevel >= LogLevel.Warning) {
                UnityEngine.Debug.LogWarning(msg);
            }
        }

        public static void Error(string msg) {
            if (logLevel >= LogLevel.Error) {
                UnityEngine.Debug.LogError(msg);
            }
        }

        public static void Fatal(string msg) {
            if (logLevel >= LogLevel.Error) {
                UnityEngine.Debug.LogError(msg);
            }
        }
    }





    static class LogEx {
        private const string ModuleLogStr = "[{0}]==> {1}";
        public static void Info(this ILog log, string msg) {
            XLog.Info(string.Format(ModuleLogStr, log.Tag, msg), Color.green);
        }

        public static void Warn(this ILog log, string msg) {
            XLog.Warn(string.Format(ModuleLogStr, log.Tag, msg));
        }

        public static void Error(this ILog log, string msg) {
            XLog.Error(string.Format(ModuleLogStr, log.Tag, msg));
        }
    }
}