using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using XFramework;

namespace XFramework.Editor {
    internal static class CommonMenu {
        public const string MenuRoot = EditorConst.EditorMenuRoot;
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

        [MenuItem(MenuTools + "清理缓存")]
        private static void ClearPlayerPrefas() {
            if (EditorUtility.DisplayDialog("tips","clear all key?","ok","cancel")) {
                PlayerPrefs.DeleteAll();
            }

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


        [MenuItem(MenuRoot + "复制热更DLL")]
        private static void CopyHotfixDll() {
            var tag = EditorUserBuildSettings.activeBuildTarget.ToString();
            string path = EditorUtil.ProjPath + "HybridCLRData\\HotUpdateDlls\\" + tag + "\\XHotfix.dll";
            string targetPath = AppConst.ResRootPath + AppConst.DllPath;
            XFramework.FileUtil.Copy(path,targetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            XLog.Info($"CopyHotfixDll: sourceFilePath:{path} targetFilePath:{targetPath}");
        }



        [MenuItem(MenuRoot + "Com Test")]
        private static void Test() {
            string path = "Assets/StreamingAssets/46fd69b616ccd96df64ea1da9cf30fc9";
            var bundle = AssetBundle.LoadFromFile(path);
            UnityEngine.Debug.Log($"LoadFromFile：{bundle == null}");
            var obj = bundle.LoadAsset("LoginWindow");
            UnityEngine.Debug.Log($"LoginWindow：{obj == null}");
            obj = bundle.LoadAsset("LoginWindow.prefab");
            UnityEngine.Debug.Log($"LoginWindow.prefab：{obj == null}");
            obj = bundle.LoadAsset("Assets/Res/UI/Login/LoginWindow.prefab");
            UnityEngine.Debug.Log($"Assets/Res/UI/Login/LoginWindow.prefab：{obj == null}");
            bundle.Unload(true);
        }

        [MenuItem(MenuRoot + "Com Test1")]
        private static void Test1() {
            foreach (var item in UnityEditor.EditorBuildSettings.scenes) {
                UnityEngine.Debug.Log($"LoginWindow.prefab：{item.path}");
            }
        }


        //[MenuItem(MenuRoot + "Version Test")]
        //private static void VersionTest() {
        //    string path = "C:\\Users\\Vayne\\Desktop\\a.txt";
        //    ushort version = 6;
        //    byte[] bytes = BitConverter.GetBytes(version);
        //    byte[] content;
        //    bool isOvl = true;
        //    using
        //
        //
        //    fs = new(path,FileMode.OpenOrCreate);
        //    using BinaryReader reader = new(fs);
        //    using BinaryWriter writer = new BinaryWriter(fs);
        //    content = reader.ReadBytes((int)fs.Length);
        //    fs.Position = 0;
        //    writer.Write(bytes);
        //    var start = isOvl ? 2 : 0;
        //    var count = isOvl ? content.Length - 2 : content.Length;
        //    writer.Write(content,start,count);
        //}

        //[MenuItem(MenuRoot + "Version Test1")]
        //private static void VersionTest1() {
        //    BuildTools.GetFileDicByDir(@"D:\\SelfProj\\XFramework\\UnityProj\\Bundle\\projTestAnd","*.bundle");
        //}




    }
}