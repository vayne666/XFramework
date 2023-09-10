using System.Diagnostics;
using UnityEngine;

#if UNITY_EDITOR

using UnityEditor;
using System.Reflection;

#endif

namespace XFramework {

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
        private static LogType logType = LogType.Error;

        public static LogType LogType {
            get => logType;
            set {
                logType = value;
                UnityEngine.Debug.unityLogger.filterLogType = logType;
            }
        }

        [Conditional("XLOG_DEBUG")]
        public static void Debug(string msg) {
            Info(msg,LogColor.cyan);
        }

        [Conditional("XLOG_DEBUG")]
        public static void Info(string msg) {
            UnityEngine.Debug.Log(msg);
        }

        [Conditional("XLOG_DEBUG")]
        public static void Info(string msg,LogColor color) {
            Info(string.Format(ColorLogStr,color,msg));
        }

        [Conditional("XLOG_DEBUG")]
        public static void Warn(string msg) {
            UnityEngine.Debug.LogWarning(msg);
        }

        [Conditional("XLOG_DEBUG")]
        public static void Error(string msg) {
            UnityEngine.Debug.LogError(msg);
        }

        [Conditional("XLOG_DEBUG")]
        public static void Fatal(string msg) {
            UnityEngine.Debug.LogError(msg);
        }

#if UNITY_EDITOR
        private static int csInstanceId = 0;

        private static readonly System.Text.RegularExpressions.Regex LogRegex = new(@" \(at (.+)\:(\d+)\)\r?\n");
        private static readonly string LogCsPath = "Assets/XFramework/Runtime/Base/Log/XLog.cs";

        [UnityEditor.Callbacks.OnOpenAsset(-1)]
        public static bool OpenAsset(int instanceID,int line) {
            if (csInstanceId == 0) {
                csInstanceId = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.MonoScript>(LogCsPath).GetInstanceID();
            }
            if (instanceID != csInstanceId) return false;
            if (line == -1) return false;
            var trackInfo = GetStackTrace();
            // 不是在Log界面点击的！
            if (string.IsNullOrEmpty(trackInfo))
                return false;
            var match = LogRegex.Match(trackInfo);
            if (!match.Success) return false;
            match = match.NextMatch();
            if (!match.Success) return false;
            if (match.Groups[1].Value == LogCsPath) match = match.NextMatch();
            if (!match.Success) return false;
            var file = match.Groups[1].Value;
            var lineId = int.Parse(match.Groups[2].Value);
            //UnityEngine.Debug.Log($"ins id:{file} line:{lineId}");
            UnityEditorInternal.InternalEditorUtility.OpenFileAtLineExternal(file,lineId);
            return true;
        }

        public static void OnLog(string condition,string stackTrace,LogType type) {
        }

        private static string GetStackTrace() {
            var editorWindowAssembly = typeof(EditorWindow).Assembly;
            var consoleWindowType = editorWindowAssembly.GetType("UnityEditor.ConsoleWindow");

            var consoleWindowFieldInfo = consoleWindowType.GetField(
                "ms_ConsoleWindow",BindingFlags.Static | BindingFlags.NonPublic);

            var consoleWindow = consoleWindowFieldInfo.GetValue(null) as EditorWindow;

            if (consoleWindow != EditorWindow.focusedWindow) {
                return null;
            }

            var activeTextFieldInfo = consoleWindowType.GetField(
                "m_ActiveText",BindingFlags.Instance | BindingFlags.NonPublic);

            return (string)activeTextFieldInfo.GetValue(consoleWindow);
        }

#endif
    }

    internal static class LogEx {

        //private const string ModuleLogStr = "[{0}]==> {1}";
        private const string ModuleLogStr = "<color={0}>[{1}]==>{2}</color>";

        [Conditional("XLOG_DEBUG")]
        public static void Info(this ILog log,string msg) {
            XLog.Info(string.Format(ModuleLogStr,LogColor.cyan,log.Tag,msg));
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