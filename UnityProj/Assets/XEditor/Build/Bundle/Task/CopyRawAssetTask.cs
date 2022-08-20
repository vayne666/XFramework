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
    internal class CopyRawAssetTask : IBuildTask {
        public int Version => 1;


        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;
        [InjectContext(ContextUsage.InOut)] IRawAssetsList m_RawAssetsList;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;
        public ReturnCode Run() {

            List<string> assets = new List<string>();

            foreach (var item in m_BuildBundleParam.bundleConfig.items) {
                if (item.isRawAssets) {
                    var files = XFrame.FileUtil.GetFilesByExts(item.path, item.searchType.Split(','));
                    if (files != null) assets.AddRange(files);
                }
            }

            if (assets.Count <= 0) return ReturnCode.SuccessNotRun;
            foreach (var asset in assets) {
                string name = XFrame.FileUtil.SysPathToUnityPath(asset);
                name = name.StartsWith(GameConfig.Instance.resRootPath) ? name = name[GameConfig.Instance.resRootPath.Length..] : name;
                XFrame.FileUtil.Copy(asset, m_Parameters.GetOutputFilePathForIdentifier(name.ToLower()));
                m_RawAssetsList.rawAssets.Add(name);
            }
            return ReturnCode.Success;
        }

        private void CopyFiles() {

        }
    }
}
