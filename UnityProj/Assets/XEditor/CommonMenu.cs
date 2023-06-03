using Codice.CM.WorkspaceServer.DataStore.Configuration;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using XFrame;
using static Codice.CM.WorkspaceServer.WorkspaceTreeDataStore;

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
                clearLogMethod = logEntries.GetMethod("Clear",BindingFlags.Static | BindingFlags.Public);
            }

            clearLogMethod?.Invoke(null,null);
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
            EditorUtil.OpenFolder(EditorUtil.ProjPath);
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
            string path = "D:\\Resource\\Art\\test.rar";
            var data = File.ReadAllBytes(path);
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Restart();
            HashUtil.Md5(data);
            UnityEngine.Debug.Log($"md5:{stopwatch.ElapsedMilliseconds.ToString()}");
            stopwatch.Restart();
            HashUtil.SpookyHash(data);
            UnityEngine.Debug.Log($"128:{stopwatch.ElapsedMilliseconds.ToString()}");

        }

        [MenuItem(MenuRoot + "Com Test1")]
        private static void Test1() {
            string path = "D:\\Resource\\Unity插件\\demo\\uRPG - Singleplayer RPG.unitypackage";
            var data = File.ReadAllBytes(path);
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Restart();
            HashUtil.SpookyHash(data);
            UnityEngine.Debug.Log($"128:{stopwatch.ElapsedMilliseconds.ToString()}");
            stopwatch.Restart();
            HashUtil.Md5(data);
            UnityEngine.Debug.Log($"md5:{stopwatch.ElapsedMilliseconds.ToString()}");

        }

        [MenuItem(MenuRoot + "Build Test")]
        private static void BuildTest() {
            var builds = BuildBundle.CreateAssetBundleBuild(BundleConfig.Instance.items);
            string str = string.Empty;
            foreach (var build in builds) {
                str = string.Empty;
                str += build.assetBundleName + "___";
                foreach (var name in build.assetNames) {
                    str += name + "|";
                }
                UnityEngine.Debug.Log(str);
            }

        }

        [MenuItem(MenuRoot + "Version Test")]
        private static void VersionTest() {
            string path = "C:\\Users\\Vayne\\Desktop\\a.txt";
            ushort version = 6;
            byte[] bytes = BitConverter.GetBytes(version);
            byte[] content;
            bool isOvl = true;
            using FileStream fs = new(path,FileMode.OpenOrCreate);
            using BinaryReader reader = new(fs);
            using BinaryWriter writer = new BinaryWriter(fs);
            content = reader.ReadBytes((int)fs.Length);
            fs.Position = 0;
            writer.Write(bytes);
            var start = isOvl ? 2 : 0;
            var count = isOvl ? content.Length - 2 : content.Length;
            writer.Write(content,start,count);
        }

        [MenuItem(MenuRoot + "Version Test1")]
        private static void VersionTest1() {
            BuildTools.GetFileDicByDir(@"D:\\SelfProj\\XFramework\\UnityProj\\Bundle\\projTestAnd","*.bundle");
        }




    }
}