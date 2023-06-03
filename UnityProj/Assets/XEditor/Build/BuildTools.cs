using System;
using System.IO;
using XFrame;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine;
using System.Text;

namespace XEditor {
    public class BuildTools {
        public static void BuildAppBySetting() {

        }

        public static void BuildAppByCommand() { }

        public static void BuildBundleBySetting() {

        }

        public static void BuildBundleByCommand() { }

        #region Version
        public static VersionData GetVersionData(string channel) {
            string path = Path.Combine(EditorUtil.ProjPath,EditorConst.UpdatepPath,channel,AppConst.VersionName);
            if (File.Exists(path)) {
                var text = File.ReadAllText(path);
                VersionData versionData = new VersionData(text);
                return versionData;
            }
            return null;
        }
        #endregion



        public static string GetUpdatePath(string channel) {

            return Path.Combine(EditorUtil.ProjPath,EditorConst.UpdatepPath,channel);
        }
        public static string GetBundlePath(string channel) {
            return Path.Combine(EditorUtil.ProjPath,EditorConst.BundlePath,channel);
        }




        public static string GetBuildPath(string channel) {
            var time = DateTime.Now.ToString("yyMMdd");
            return EditorUtil.ProjPath + EditorConst.BuildPath + channel + "/" + time + "/";
        }



        //public static string GetAppName(string name, bool isDebug) {
        //    var time = DateTime.Now.ToString("yyMMdd");
        //    return GetAppName(name, isDebug, time);
        //}

        public static string GetAppName(string name,bool isDebug,string time) {
            string appName = string.Empty;
            appName = string.Format("{0}_{1}{2}",name,time,isDebug ? "_debug" : "");
#if UNITY_ANDROID
            appName += ".apk";
#elif UNITY_STAND
            appName += ".exe";
#endif

            return appName;
        }
        [MenuItem("BuildTools/Test")]
        public static void Test() {
            BuildApp.SetAppIcon("",BuildTarget.StandaloneWindows);
            //BuildApp.SetSplash("Assets/App/Splash/Splash.png");

            AssetDatabase.Refresh();
        }


        /// <summary>
        /// 向文件写入两个字节版本号
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="version"></param>
        /// <param name="isOverwrite"></param>
        /// <returns></returns>
        public static bool WriteVersion(string filePath,ushort version,bool isOverwrite) {
            if (File.Exists(filePath)) {
                var bytes = BitConverter.GetBytes(version);
                using FileStream fs = new(filePath,FileMode.Open);
                using BinaryReader reader = new(fs);
                using BinaryWriter writer = new(fs);
                var content = reader.ReadBytes((int)fs.Length);
                fs.Position = 0;
                writer.Write(bytes);
                var start = isOverwrite ? 2 : 0;
                var count = isOverwrite ? content.Length - 2 : content.Length;
                writer.Write(content,start,count);
                return true;
            }
            return false;
        }





        public static Dictionary<string,string> GetFileDicByDir(string directory,string searchPattern) {
            Dictionary<string,string> res = new();
            if (!Directory.Exists(directory)) {
                Debug.LogError($"NOT FIND DIR");
                return res;
            }
            var files = Directory.GetFiles(directory,searchPattern,SearchOption.AllDirectories);
            Debug.Log($"file count:{files.Length}");
            foreach (var file in files) {
                var hash = HashUtil.SpookyHashFile(file);
                var fileName = file.Replace(directory,"").Replace("\\",@"/");
                if (fileName.StartsWith('/')) {
                    fileName = fileName.Remove(0,1);
                }
                Debug.Log($"{fileName}|{hash}");
                res.Add(fileName,hash);
            }

            return res;
        }

        public static Dictionary<string,string> GetFileDicByFileList(string filePath) {
            Dictionary<string,string> res = new();
            if (File.Exists(filePath)) {
                var lines = File.ReadAllLines(filePath);
                foreach (var item in lines) {
                    if (!string.IsNullOrEmpty(item)) {
                        var strs = item.Split('=');
                        res.Add(strs[0],strs[1]);
                    }
                }
            }
            return res;
        }

        public static void SaveFileList(Dictionary<string,string> res,string filePath) {
            StringBuilder stringBuilder = new();
            foreach (var item in res) {
                stringBuilder.AppendLine($"{item.Key}={item.Value}");
            }
            XFrame.FileUtil.Save(filePath,stringBuilder.ToString());
        }

    }
}