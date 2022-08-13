using System.Collections.Generic;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Content;
using XFrame;
using LogLevel = UnityEditor.Build.Pipeline.Interfaces.LogLevel;
using LitJson;

namespace XEditor {
    internal class CreateManifestTask : IBuildTask {
        public int Version => 1;
        [InjectContext(ContextUsage.In)] IBundleBuildContent m_BuildContent;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;
        [InjectContext(ContextUsage.In, true)] IBundleBuildResults m_BuildResults;
        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;
        public ReturnCode Run() {
            List<BundleInfo> bundleInfos = new List<BundleInfo>();
            ByteBuff buff = new ByteBuff(new System.IO.MemoryStream());
            var len = GameConfig.Instance.resRootPath.Length;
            foreach (var item in m_BuildResults.BundleInfos) {
                if (m_BuildContent.BundleLayout.TryGetValue(item.Key, out var assets)) {
                    BundleInfo info = new() {
                        bundleName = item.Key.Replace("\\", "/")
                    };
                    if (item.Value.Dependencies != null) {
                        info.bundleDependencies = new string[item.Value.Dependencies.Length];
                        for (int i = 0; i < item.Value.Dependencies.Length; i++) {
                            info.bundleDependencies[i] = item.Value.Dependencies[i].Replace("\\", "/");
                        }
                    }
                    if (assets != null) {
                        info.assetNames = new string[assets.Count];
                        for (int i = 0; i < assets.Count; i++) {
                            var path = AssetDatabase.GUIDToAssetPath(assets[i]);
                            info.assetNames[i] = path.Substring(len);
                        }
                    }
                    bundleInfos.Add(info);
                }
            }
            buff.WriteInt(bundleInfos.Count);
            for (int i = 0; i < bundleInfos.Count; i++) {
                bundleInfos[i].Serializable(buff);
            }
            XFrame.FileUtil.Save(m_Parameters.GetOutputFilePathForIdentifier(AppConst.Manifest), buff.Bytes);
            buff.Dispose();
            string json = JsonMapper.ToJson(bundleInfos);
            XFrame.FileUtil.Save(m_Parameters.GetOutputFilePathForIdentifier(AppConst.Manifest + ".json"), json);
            return ReturnCode.Success;
        }
    }
}
