using System.Collections.Generic;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Content;
using XFramework;

namespace XFramework.Editor {
    internal class CopyRawAsset : IBuildTask {
        public int Version => 1;
        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;
        public ReturnCode Run() {

            List<string> assets = m_BuildBundleParam.bundleLayout.rawAsset;
            var rootPath = m_BuildBundleParam.bundleLayout.prefixPath;
            if (assets.Count <= 0) return ReturnCode.SuccessNotRun;
            foreach (var asset in assets) {
                string name = XFramework.XFileUtil.SysPathToUnityPath(asset);
                name = name.StartsWith(rootPath) ? name = name[rootPath.Length..] : name;
                XFramework.XFileUtil.Copy(asset,m_Parameters.GetOutputFilePathForIdentifier(name));
            }
            return ReturnCode.Success;
        }
    }
}
