using System;
using System.IO;
using XFrame;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using Unity.VisualScripting.YamlDotNet.Core;
using static UnityEditor.Progress;
using System.Linq;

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

        public static byte[] GetManifestData(string channel) {
            var path = Path.Combine(GetUpdatePath(channel),AppConst.Manifest);
            return File.ReadAllBytes(path);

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


        public static void CopyAllFile2Streaming(string channel) {
            XFrame.FileUtil.DeleteDirectoryAllFile(Application.streamingAssetsPath);
            var path = GetUpdatePath(channel);
            VersionData versionData = BuildTools.GetVersionData(channel);
            var bundlePath = GetBundlePath(channel);
            string infoPath = Path.Combine(path,string.Format(EditorConst.BundleInfoName,versionData.resVersion));
            var files = GetBundleInfosName2Hash(infoPath);
            var targetRoot = Application.streamingAssetsPath + "\\";
            List<string> appFiles = new List<string>();
            foreach (var file in files) {
                var s = Path.Combine(bundlePath,file.Key);
                var t = Path.Combine(targetRoot,file.Value);
                Debug.Log($"CopyFile s:{s} t:{t}");
                XFrame.FileUtil.Copy(s,t);
                appFiles.Add(file.Value);
            }
            AssetDatabase.Refresh();
            SaveAppSourceFiles(appFiles);

        }

        public static void CopyFile2StreamingByFiles(string sourcePath,List<string> files) {
            var targetRoot = Application.streamingAssetsPath + "\\";
            foreach (var item in files) {
                XFrame.FileUtil.Copy(sourcePath + item,targetRoot + item);
            }
            AssetDatabase.Refresh();
        }

        private static Dictionary<string,string> GetBundleInfosHash2Name(string channel) {
            var path = GetUpdatePath(channel);
            VersionData versionData = BuildTools.GetVersionData(channel);
            string infoPath = Path.Combine(path,string.Format(EditorConst.BundleInfoName,versionData.resVersion));
            if (File.Exists(infoPath)) {
                var lines = File.ReadLines(infoPath);
                Dictionary<string,string> files = new Dictionary<string,string>();
                foreach (var line in lines) {
                    var strs = line.Split('=');
                    files[strs[1]] = strs[0];
                }
                return files;
            }
            return null;
        }

        private static Dictionary<string,string> GetBundleInfosName2Hash(string channel) {
            var path = GetUpdatePath(channel);
            VersionData versionData = BuildTools.GetVersionData(channel);
            string infoPath = Path.Combine(path,string.Format(EditorConst.BundleInfoName,versionData.resVersion));
            if (File.Exists(infoPath)) {
                var lines = File.ReadLines(infoPath);
                Dictionary<string,string> files = new Dictionary<string,string>();
                foreach (var line in lines) {
                    var strs = line.Split('=');
                    files[strs[0]] = strs[1];
                }
                return files;
            }
            return null;
        }

        public static void SaveAppSourceFiles(List<string> files) {
            var path = Application.dataPath + "\\Resources\\" + AppConst.AppSource;
            StringBuilder builder = new();
            foreach (var item in files) {
                builder.Append(item);
                builder.Append("\n");
            }
            XFrame.FileUtil.Save(path,builder.ToString());
            AssetDatabase.Refresh();
        }


        public static void GenAppSourceFileListAll(string channel) {
            var bundleInfos = GetBundleInfosName2Hash(channel);
            List<string> sourceFiles = new List<string>();
            var bundlePath = GetBundlePath(channel) + "\\";
            var targetRoot = Application.streamingAssetsPath + "\\";
            foreach (var bundleInfo in bundleInfos) {
                if (Path.GetExtension(bundleInfo.Key) == EditorConst.BundleExt) {
                    XFrame.FileUtil.Copy(bundlePath + bundleInfo.Key,targetRoot + bundleInfo.Value);
                    sourceFiles.Add(bundleInfo.Value);
                }
            }
            SaveAppSourceFiles(sourceFiles);
        }

        public static void GenAppSourceFileList(string channel,string filePath) {
            if (!File.Exists(filePath)) return;
            XFrame.FileUtil.DeleteDirectoryAllFile(Application.streamingAssetsPath);
            var lines = File.ReadAllLines(filePath);
            var bundlePath = GetBundlePath(channel) + "\\";
            var bundleInfos = GetBundleInfosHash2Name(channel);
            ResManifest resManifest = new ResManifest();
            resManifest.DeserializableData(GetManifestData(channel));
            var targetRoot = Application.streamingAssetsPath + "\\";
            List<string> sourceFiles = new List<string>();
            foreach (var line in lines) {
                if (string.IsNullOrEmpty(line)) continue;
                // ab 文件，原生文件
                var bundle = resManifest.GetBundleName(line);
                if (!string.IsNullOrEmpty(bundle)) {
                    //ab 文件
                    var fileName = bundleInfos[bundle];
                    sourceFiles.Add(bundle);
                    Debug.Log($"copy bundle: name{fileName} bundle:{bundle}");
                    XFrame.FileUtil.Copy(bundlePath + fileName,targetRoot + bundle);
                    var depends = resManifest.GetDependencies(bundle);
                    if (depends != null) {
                        foreach (var item in depends) {
                            fileName = bundleInfos[item];
                            if (string.IsNullOrEmpty(fileName)) continue;
                            Debug.Log($"copy depend: name{fileName} bundle:{bundle}");
                            XFrame.FileUtil.Copy(bundlePath + fileName,targetRoot + item);
                        }
                    }
                }
            }
            SaveAppSourceFiles(sourceFiles.Distinct().ToList());
        }

        private static void CopyChannelConfig() {

        }
    }
}