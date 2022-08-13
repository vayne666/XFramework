using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {
    public enum LogLevel {
        None = 0,
        Info,
        Warning,
        Error,
    }

    /// <summary>
    /// https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/StyledText.html#ColorNames
    /// </summary>
    public static class XLog {
        private const string ColorLogStr = "<color={0}>{1}</color>";
        private const string InfoLogStr = "<color=lime>[{0}]==> {1}</color>";
        private const string ModuleLogStr = "[{0}]==> {1}";
        private static LogLevel logLevel = LogLevel.Error;

        public static LogLevel LogLevel {
            get => logLevel;
            set {
                logLevel = value;
                UnityEngine.Debug.unityLogger.logEnabled = (value != LogLevel.None);
            }
        }

        public static void LogInfo(this ILog log, string msg) {
            if (logLevel >= LogLevel.Info) Debug.Log(string.Format(InfoLogStr, log.Tag, msg));
        }

        public static void LogWarning(this ILog log, string msg) {
            if (logLevel >= LogLevel.Warning) Debug.LogWarningFormat(ModuleLogStr, log.Tag, msg);
        }

        public static void LogError(this ILog log, string msg) {
            if (logLevel >= LogLevel.Error) Debug.LogErrorFormat(ModuleLogStr, log.Tag, msg);
        }

        public static void Log(string msg) {
            if (logLevel >= LogLevel.Info) Debug.Log(msg);
        }

        public static void LogWarning(string msg) {
            if (logLevel >= LogLevel.Warning) Debug.LogWarning(msg);
        }

        public static void LogError(string msg) {
            if (logLevel >= LogLevel.Error) Debug.LogError(msg);
        }

        public static void LogBlue(string msg) {
            Log(string.Format(ColorLogStr, "blue", msg));
        }

        public static void LogCyan(string msg) {
            Log(string.Format(ColorLogStr, "cyan", msg));
        }

        public static void LogYellow(string msg) {
            Log(string.Format(ColorLogStr, "yellow", msg));
        }


#if UNITY_EDITOR
        private static int instanceId;

        // [OnOpenAsset(0)]
        // public static bool OpenAsset(int instanceID, int line) {
        //     var id = AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/XFrame/Core/Log/XLog.cs");
        //     Log($"my ins id{id.GetInstanceID()}");
        //     Log($"ins id{instanceID},line:{line}");
        //     return false;
        // }

#endif
    }
}