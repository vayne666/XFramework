using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;
using XFramework;
using FileUtil = XFramework.XFileUtil;

namespace XFramework.Editor {
    public class BundleLayout {
        public string prefixPath;
        private string bundleExt = ".bundle";
        public List<AssetBundleBuild> builds;
        public Dictionary<string,AssetBundleBuild> addressBuilds;
        public List<string> rawAsset;
        public BundleLayout(List<BundleConfigItem> items,string prefixPath = "Assets/Res/",string bundleExt = ".bundle") {
            this.prefixPath = prefixPath;
            this.bundleExt = bundleExt;
            builds = new();
            addressBuilds = new();
            rawAsset = new List<string>();
            foreach (BundleConfigItem item in items) {
                if (item.isRaw) {
                    var files = XFileUtil.GetFilesByExts(item.path,GetExits(item.searchType));
                    var temp = files.Select(t => t.Replace(@"\","/"));
                    rawAsset.AddRange(temp);
                } else {
                    Pack(item);
                }
            }

        }


        public string GetAllAssetInfo() {
            StringBuilder builder = new StringBuilder();
            foreach (AssetBundleBuild build in builds) {
                builder.AppendLine($"bundle: {build.assetBundleName}");
                foreach (var item in build.assetNames) {
                    builder.AppendLine($"   asset: {item}");
                }
            }
            foreach (var item in rawAsset) {
                builder.AppendLine($"rawAsset: {item}");
            }

            return builder.ToString();
        }




        public void Pack(BundleConfigItem config) {
            switch (config.packType) {
                case PackType.Single:
                    PackSignle(config.path,config.searchType,config.isAddress);
                    break;
                case PackType.Folder:
                    PackFolder(config.path,config.searchType,config.isAddress);
                    break;
                case PackType.FolderRecursively:
                    PackFolderRecursively(config.path,config.searchType,config.isAddress);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 目录下每个文件打一个包
        /// </summary>
        /// <param name="path"></param>
        /// <param name="searchType"></param>
        public void PackSignle(string path,string searchType,bool isAddress = true) {
            string[] exts = searchType.Split(',');
            var files = XFramework.XFileUtil.GetFilesByExts(path,exts);
            if (files == null || files.Count() < 1) return;
            foreach (var file in files) {
                AddFile(file,isAddress);
            }
        }

        /// <summary>
        /// 文件夹打一个包
        /// </summary>
        /// <param name="path"></param>
        /// <param name="searchType"></param>
        public void PackFolder(string path,string searchType,bool isAddress = true) {
            string[] exts = searchType.Split(',');
            var files = XFramework.XFileUtil.GetFilesByExts(path,exts);
            if (files == null || files.Count() < 1) return;
            AddFiles(path,files,isAddress);
        }

        /// <summary>
        /// 目录下，每个目录打一个包
        /// </summary>
        /// <param name="path"></param>
        /// <param name="searchType"></param>
        public void PackFolderRecursively(string path,string searchType,bool isAddress = true) {
            string[] exts = GetExits(searchType);
            DirectoryInfo info = new DirectoryInfo(path);
            var directoryInfos = info.GetDirectories("*",SearchOption.AllDirectories);
            var files = XFramework.XFileUtil.GetFilesByExts(path,exts,SearchOption.TopDirectoryOnly);
            AddFiles(path,files);

            foreach (var directory in directoryInfos) {
                var dir = directory.FullName;
                files = XFramework.XFileUtil.GetFilesByExts(dir,exts,SearchOption.TopDirectoryOnly);
                AddFiles(dir,files,isAddress);
            }
        }




        private void AddFiles(string path,IEnumerable<string> files,bool isAddress = true) {
            if (string.IsNullOrEmpty(path)) return;
            if (files == null || files.Count() < 1) return;
            var bundleName = GetBundleName(path);
            AssetBundleBuild build = new() {
                assetNames = files.Select(t => XFramework.XFileUtil.SysPathToUnityPath(t)).ToArray(),
                addressableNames = files.Select(t => GetAddressableName(XFramework.XFileUtil.SysPathToUnityPath(t))).ToArray(),
                assetBundleName = bundleName
            };
            builds.Add(build);
            if (isAddress) addressBuilds.Add(bundleName,build);
        }

        private void AddFile(string file,bool isAddress = true) {
            var asset = XFramework.XFileUtil.SysPathToUnityPath(file);
            var addressName = GetAddressableName(asset);
            Debug.Log(addressName);
            var bundleName = GetBundleName(asset);
            AssetBundleBuild build = new() {
                assetNames = new string[] { asset },
                addressableNames = new string[] { addressName },
                assetBundleName = bundleName,
            };
            builds.Add(build);
            if (isAddress) addressBuilds.Add(bundleName,build);
        }



        private string[] GetExits(string searchType) {
            string[] exts = searchType.Split(',');
            return exts;
        }


        private string GetBundleName(string path) {
            string name = XFramework.XFileUtil.SysPathToUnityPath(path);
            name = name.StartsWith(prefixPath) ? name[prefixPath.Length..] : name;
            if (name.Contains('.')) {
                name = (name[..name.LastIndexOf(".",StringComparison.Ordinal)] + bundleExt);
            } else {
                name = (name + "/" + Path.GetFileNameWithoutExtension(name) + bundleExt);
            }
            return name;
        }

        private string GetAddressableName(string path) {
            return path.Replace(AppConst.ResRootPath,"");
        }

    }
}
