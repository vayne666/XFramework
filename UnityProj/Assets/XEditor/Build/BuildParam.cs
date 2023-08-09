using System;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEditor.Build.Reporting;
using UnityEngine;
using XFrame;

namespace XEditor {

    public enum BuildType {
        Standard,
        Bundle,
        Version,
    }

    public class BuildParam {
        private const char Flag = '-';
        protected readonly Dictionary<string,string> inputParams = new Dictionary<string,string>();
        public BuildTarget target;
        public BuildTargetGroup targetGroup;
        public string buildTime;

        /// <summary>
        /// 是否拉取更新
        /// </summary>
        public bool isUpdateAssets;

        public string channelName;


        public BuildParam() {
            ReadParamsByCommand();
            isUpdateAssets = GetBoolValue("isUpdateAssets");
            channelName = this["channelName"];
            target = EditorUserBuildSettings.activeBuildTarget;
            targetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
            buildTime = TimeUtil.Time.ToString();

        }



        protected void ReadParamsByCommand() {
            var args = System.Environment.GetCommandLineArgs();
            foreach (var item in args) {
                if (item.Contains(Flag)) {
                    var temp = item.Split(Flag);
                    inputParams[temp[0]] = temp[1];
                }
            }
        }
        public string this[string key] {
            get {
                string res = string.Empty;
                inputParams.TryGetValue(key,out res);
                return res;
            }
        }

        protected bool GetBoolValue(string key) {
            var str = this[key];
            return str == "True";
        }
        protected int GetIntValue(string key) {
            int.TryParse(key,out int res);
            return res;
        }
    }


    public class BuildAppParam : BuildParam {
        public string[] scenes;
        public string appIdentifier;
        public string iconPath;
        public string splashPath;
        public string appName;
        public string appDisplayName;
        public VersionData versiondata;
        public string ShowVersion => versiondata.ToString();
        public int AppVersion => versiondata.appVersion;
        public bool isDebug;
        //dev
        public bool isDev;
        public bool isProfiler;
        public bool isDeepProfilr;
        public bool isCopyPdb;
        public BuildAppParam() {
            scenes = new string[] { "Assets/Scenes/Init.unity" };
        }
        public static BuildAppParam GetByChannel(Channel config) {
            BuildAppParam appParam = new() {
                appName = config.appName,
                appDisplayName = config.appDisplayName,
                appIdentifier = config.appIdentifier,
                iconPath = config.iconPath,
                splashPath = config.splashPath,
                channelName = config.channelName
            };
            return appParam;
        }
    }

    public class BuildBundleParam : IContextObject {

        public const string BundleInfoName = "bundleInfo{0}.txt";

        public string path;
        public bool isUseCache = true;
        public bool isAppendHash = false;
        public BuildCompression compression = BuildCompression.LZ4;
        public BuildTarget target;
        public BundleLayout bundleLayout;
        public BuildType buildType;
        public bool forceReBuild;
        public int version;
        public string updatePath;


        public string GetBundleInfoPath(int version) {
            return Path.Combine(updatePath,string.Format(BundleInfoName,version));
        }


    }



    public interface IRawAssetsList : IContextObject {
        public List<string> rawAssets { get; }
    }

    public class RawAssetsList : IRawAssetsList, IContextObject {
        public List<string> rawAssets { get; private set; }

        public RawAssetsList() {
            rawAssets = new List<string>();
        }
    }



    public interface IAssetInfos : IContextObject {
        public Dictionary<string,AssetInfo> assets { get; }
    }

    public class AssetInfos : IAssetInfos {
        public Dictionary<string,AssetInfo> assets { get; private set; }

        public AssetInfos() {
            assets = new Dictionary<string,AssetInfo>();
        }
    }


    public class AssetInfo {
        public string path;
        public string hash;
        public long size;
    }
}