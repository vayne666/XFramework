using System.Collections.Generic;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Content;
using XFrame;

namespace XEditor {
    internal class CopyRawAsset : IBuildTask {
        public int Version => 1;
        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;
        public ReturnCode Run() {

            List<string> assets = m_BuildBundleParam.bundleLayout.rawAsset;
            var rootPath = m_BuildBundleParam.bundleLayout.prefixPath;
            if (assets.Count <= 0) return ReturnCode.SuccessNotRun;
            foreach (var asset in assets) {
                string name = XFrame.FileUtil.SysPathToUnityPath(asset);
                name = name.StartsWith(rootPath) ? name = name[rootPath.Length..] : name;
                XFrame.FileUtil.Copy(asset,m_Parameters.GetOutputFilePathForIdentifier(name.ToLower()));
            }
            return ReturnCode.Success;
        }
    }
}
