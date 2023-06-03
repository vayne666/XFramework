using System.Diagnostics;
using UnityEngine;
namespace XFrame {
    public enum LogLevel {
        None = 0,
        Debug,
        Info,
        Warning,
        Error,
        Fatal,
    }

    public enum LogColor {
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


    /// <summary>
    /// https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/StyledText.html#ColorNames
    /// </summary>
    public static class XLog {
        private const string ColorLogStr = "<color={0}>{1}</color>";
        private static LogLevel logLevel = LogLevel.Error;


        public static LogLevel LogLevel {
            get => logLevel;
            set {
                logLevel = value;
                UnityEngine.Debug.unityLogger.logEnabled = (value != LogLevel.None);
            }
        }


        [Conditional("XLOG_DEBUG")]
        public static void Debug(string msg) {
            if (logLevel >= LogLevel.Debug) Info(msg,LogColor.cyan);
        }

        [Conditional("XLOG_DEBUG")]
        public static void Info(string msg) {
            if (logLevel >= LogLevel.Info) UnityEngine.Debug.Log(msg);
        }

        [Conditional("XLOG_DEBUG")]
        public static void Info(string msg,LogColor color) {
            Info(string.Format(ColorLogStr,color,msg));
        }

        [Conditional("XLOG_DEBUG")]
        public static void Warn(string msg) {
            if (logLevel >= LogLevel.Warning) UnityEngine.Debug.LogWarning(msg);
        }

        [Conditional("XLOG_DEBUG")]
        public static void Error(string msg) {
            if (logLevel >= LogLevel.Error) UnityEngine.Debug.LogError(msg);
        }
        [Conditional("XLOG_DEBUG")]
        public static void Fatal(string msg) {
            if (logLevel >= LogLevel.Fatal) UnityEngine.Debug.LogError(msg);
        }



#if UNITY_EDITOR
        private static int csInstanceId = 0;

        [UnityEditor.Callbacks.OnOpenAsset(-1)]
        public static bool OpenAsset(int instanceID,int line) {
            if (csInstanceId == 0) {
                csInstanceId = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.MonoScript>("Assets/XFrame/Core/Log/XLog.cs").GetInstanceID();
            }
            //UnityEngine.Debug.Log($"open aseet:{instanceID == csInstanceId}");
            // UnityEngine.Debug.Log($"trace aseet:----{str}----");

            return false;

        }

        //[UnityEditor.InitializeOnLoadMethod]
        //public static void TestLog() {
        //    //UnityEditorInternal.InternalEditorUtility.OpenFileAtLineExternal()

        //}

        public static void OnLog(string condition,string stackTrace,LogType type) {

        }

#endif
    }

    static class LogEx {
        //private const string ModuleLogStr = "[{0}]==> {1}";
        private const string ModuleLogStr = "<color={0}>[{1}]==>{2}</color>";

        [Conditional("XLOG_DEBUG")]
        public static void Info(this ILog log,string msg) {
            XLog.Info(string.Format(ModuleLogStr,LogColor.green,log.Tag,msg));
        }

        [Conditional("XLOG_DEBUG")]
        public static void Warn(this ILog log,string msg) {
            XLog.Warn(string.Format(ModuleLogStr,LogColor.yellow,log.Tag,msg));
        }

        [Conditional("XLOG_DEBUG")]
        public static void Error(this ILog log,string msg) {
            XLog.Error(string.Format(ModuleLogStr,LogColor.red,log.Tag,msg));
        }
    }
}