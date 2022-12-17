using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using XFrame;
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





        [MenuItem(MenuRoot + "Com Test")]
        private static void Test() {
            XLog.Debug("调试日志");
            XLog.Info("普通日志");
            XLog.Info("变色普通日志", LogColor.gray);
            XLog.Warn("警告日志");
            XLog.Error("错误日志");
            XLog.Fatal("重大错误");
            //var qaq = XFrame.FileUtil.SysPathToUnityPath("Assets/Abc/qaq.min");
            //var qaq1 = XFrame.FileUtil.SysPathToUnityPath(@"D:\SelfProj\XFramework\UnityProj\Assets\Art");
            //Debug.Log((new BuildBundleParam() as UnityEditor.Build.Pipeline.Interfaces.IContextObject).GetType().IsInterface);
            //Debug.Log(typeof(RawAssetsList).IsInterface);

        }

        [MenuItem(MenuRoot + "Build Test")]
        private static void BuildTest() {
            var builds = BuildBundle.CreateAssetBundleBuild(BundleConfig.Instance);
            string str = string.Empty;
            foreach (var build in builds) {
                str = string.Empty;
                str += build.assetBundleName + "___";
                foreach (var name in build.assetNames) {
                    str += name + "|";
                }
                Debug.Log(str);
            }

        }


       
    }
}