using System;
using System.IO;
using XFramework;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System.Linq;

namespace XFramework.Editor {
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

        public static void CopyManifest2Resources(string channel) {
            var path = Path.Combine(GetUpdatePath(channel),AppConst.Manifest);
            var targetPath = Application.dataPath + "\\Resources\\" + AppConst.Manifest;
            XFileUtil.Copy(path,targetPath);
        }

        public static string BuildTimeFolder=> DateTime.Now.ToString("yyMMdd");

        public static string GetBuildPath(string channel) {
            return EditorUtil.ProjPath + EditorConst.BuildPath + channel + "/" + BuildTimeFolder + "/";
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



        public static void CopyAppSource(string channel) {
            var file = AssetDatabase.LoadAssetAtPath<TextAsset>(EditorConst.AppSourcePath);
            if (file == null) return;
            PatchData patchData = GetPatchData(channel);
            if (patchData == null) return;
            CopyManifest2Resources(channel);
            XFileUtil.DeleteDirectoryAllFile(Application.streamingAssetsPath);
            AssetDatabase.Refresh();
            ResManifest resManifest = new ResManifest();
            var bundlePath = GetBundlePath(channel) + "\\";
            var targetRoot = Application.streamingAssetsPath + "\\";
            var lins = file.text.Split('\n');
            HashSet<string> fileNames = new();
            foreach (var item in lins) {
                if (string.IsNullOrEmpty(item)) continue;
                string name = item.Trim();
                var assetNmae = resManifest.GetRawAssetName(name);
                if (!string.IsNullOrEmpty(assetNmae)) {
                    //原生文件
                    //Debug.Log($"copy file s:{name},t:{assetNmae}");
                    if (XFileUtil.Copy(Path.Combine(bundlePath,name),Path.Combine(targetRoot,assetNmae))) {
                        fileNames.Add(assetNmae);
                    }
                } else {
                    assetNmae = resManifest.GetBundleName(name);
                    if (string.IsNullOrEmpty(assetNmae)) continue;
                    var data = patchData.GetFileInfoByHash(assetNmae);
                    if (data != null) {
                        //Debug.Log($"copy file s:{name}, s1:{data.name},t:{assetNmae}");
                        if (XFileUtil.Copy(Path.Combine(bundlePath,data.name),Path.Combine(targetRoot,assetNmae))) {
                            fileNames.Add(assetNmae);
                        }
                    }

                }
            }
            SaveAppSourceFiles(fileNames.ToList());
        }

        public static void CopyAppSourceAll(string channel) {
            PatchData patchData = GetPatchData(channel);
            if (patchData == null) return;
            CopyManifest2Resources(channel);
            var bundlePath = GetBundlePath(channel) + "\\";
            var targetRoot = Application.streamingAssetsPath + "\\";
            HashSet<string> fileNames = new();
            foreach (var item in patchData.files) {
                Debug.Log($"copy file s:{item.name},t:{item.hash}");
                if (XFileUtil.Copy(Path.Combine(bundlePath,item.name),Path.Combine(targetRoot,item.hash))) {
                    fileNames.Add(item.hash);
                }
            }
            SaveAppSourceFiles(fileNames.ToList());
        }
        public static void SaveAppSourceFiles(List<string> files) {
            var path = Application.dataPath + "\\Resources\\" + AppConst.AppSource;
            StringBuilder builder = new();
            foreach (var item in files) {
                builder.Append(item);
                builder.Append("\n");
            }
            XFramework.XFileUtil.Save(path,builder.ToString());
            AssetDatabase.Refresh();
        }


        private static PatchData GetPatchData(string channel) {
            VersionData versionData = GetVersionData(channel);
            var path = GetUpdatePath(channel);
            string infoPath = Path.Combine(path,string.Format(EditorConst.BundleInfoName,versionData.resVersion));
            if (File.Exists(infoPath)) {
                return XJsonUtil.ToObject<PatchData>(File.ReadAllText(infoPath));
            }
            return null;
        }


        //===========================KeyStore

        public static string SDKPath(string channel) => Path.Combine(EditorUtil.ProjPath,EditorConst.SDKPath,channel) + "/";

        public static string GetKeystorePath(string channel) {
            return SDKPath(channel) + EditorConst.keystoreName;
        }

        public static string GetKeystorePwd(string channel) {
            var path = SDKPath(channel) + EditorConst.keystorePass;
            var str = XFileUtil.ReadAllText(path);
            XLog.Error($"GetKeystorePwd:{str}");
            return str;
        }

        public static void GetkeyaliasPass(string channel,out string name,out string pwd) {
            var path = SDKPath(channel) + EditorConst.keyaliasPass;
            var str = XFileUtil.ReadAllText(path);
            if (string.IsNullOrEmpty(str)) {
                name = "";
                pwd = "";
            } else {
                var strs = str.Split(';');
                name = strs[0];
                pwd = strs[1];
            }
            XLog.Error($"GetkeyaliasPass name:{name} pwd:{pwd}");
        }



    }
}