using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;

namespace XEditor {
    public class BuildParam {
        private const char Flag = '-';
        protected readonly Dictionary<string, string> inputParams = new Dictionary<string, string>();

        protected void ReadParamsByCommand() {
            var args = System.Environment.GetCommandLineArgs();
            foreach (var item in args) {
                if (item.Contains(Flag)) {
                    var temp = item.Split(Flag);
                    inputParams[temp[0]] = temp[1];
                }
            }
        }
    }


    public class BuildAppParam : BuildParam {
        public BuildTarget target;
        public BuildTargetGroup targetGroup;
        public string[] scenes;
        public string appName;
    }

    public class BuildBundleParam : IContextObject {
        public string channel;
        public bool isRebuildCurVersion;
        public bool isForceInstall;
        public bool isEncrypt;
        public bool isUseHashName;
        public BuildCompression buildCompression = BuildCompression.LZ4;
        public BundleConfig bundleConfig;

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
}