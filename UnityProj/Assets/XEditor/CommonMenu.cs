using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace XEditor {
    internal static class CommonMenu {
        private const string MenuRoot = EditorConst.EdortMenuRoot;
        private const string MenuTools = MenuRoot + "Tools/";
        private const string MenuOpenFolder = MenuRoot + "OpenFolder/";

        #region Tool

        private static MethodInfo clearLogMethod;

        [MenuItem(MenuTools + "ClearConsole &C")]
        private static void ClearConsole() {
            if (clearLogMethod == null) {
                Assembly assembly = Assembly.GetAssembly(typeof(SceneView));
                var logEntries = assembly.GetType("UnityEditor.LogEntries");
                clearLogMethod = logEntries.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public);
            }

            clearLogMethod?.Invoke(null, null);
            GUIUtility.keyboardControl = 0;
        }

        [MenuItem(MenuTools + "OpenCmd")]
        private static void OpenCmd() {
            System.Diagnostics.Process p = new System.Diagnostics.Process();
            p.StartInfo.FileName = "cmd.exe";
            p.Start();
        }

        #endregion

        #region Folder

        [MenuItem(MenuOpenFolder + "Open AssetsDataPath")]
        private static void OpenAssetsDataPath() {
            EditorUtil.OpenFolder(Path.GetFullPath(Application.dataPath));
        }

        [MenuItem(MenuOpenFolder + "Open AssetParentPath")]
        private static void OpenAssetParentPath() {
            EditorUtil.OpenFolder(EditorUtil.AssetParentPath);
        }

        [MenuItem(MenuOpenFolder + "Open PersistentDataPath")]
        private static void OpenPersistentDataPath() {
            EditorUtil.OpenFolder(Path.GetFullPath(Application.persistentDataPath));
        }

        [MenuItem(MenuOpenFolder + "Open StreamingAssetsPath")]
        private static void OpenStreamingAssetsPath() {
            EditorUtil.OpenFolder(Path.GetFullPath(Application.streamingAssetsPath));
        }

        #endregion
    }
}