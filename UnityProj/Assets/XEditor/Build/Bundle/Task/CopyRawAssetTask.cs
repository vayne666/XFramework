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
        [InjectContext(ContextUsage.InOut)] RawAssetsList m_RawAssetsList;
        public ReturnCode Run() {

            List<string> assets = new List<string>();

            foreach (var item in m_BuildBundleParam.bundleConfig.items) {
                if (item.isRawAssets) {

                }
            }

            if (assets.Count <= 0) return ReturnCode.SuccessNotRun;

            return ReturnCode.Success;
        }

        private void CopyFiles() {

        }
    }
}
