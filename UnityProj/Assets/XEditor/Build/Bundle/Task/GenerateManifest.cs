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
using static UnityEditor.Progress;
using System.IO;

namespace XEditor {
    internal class GenerateManifest : IBuildTask {
        public int Version => 1;
        [InjectContext(ContextUsage.In)] IBundleBuildContent m_BuildContent;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;
        [InjectContext(ContextUsage.In,true)] IBundleBuildResults m_BuildResults;
        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;
        [InjectContext(ContextUsage.In)] IAssetInfos m_AssetInfos;
        public ReturnCode Run() {
            List<BundleInfo> bundleInfos = new List<BundleInfo>();
            ByteBuff buff = new ByteBuff(new System.IO.MemoryStream());
            var len = m_BuildBundleParam.bundleLayout.prefixPath.Length;
            foreach (var item in m_BuildResults.BundleInfos) {
                if (m_BuildBundleParam.bundleLayout.addressBuilds.TryGetValue(item.Key,out var build)) {
                    BundleInfo info = new() {
                        bundleName = GetBundleName(item.Key),
                    };
                    if (item.Value.Dependencies != null) {

                        info.bundleDependencies = new string[item.Value.Dependencies.Length];
                        for (int i = 0; i < item.Value.Dependencies.Length; i++) {
                            info.bundleDependencies[i] = GetBundleName(item.Value.Dependencies[i]);
                        }
                    }
                    if (build.assetNames != null) {
                        info.assetNames = new string[build.assetNames.Length];
                        for (int i = 0; i < build.assetNames.Length; i++) {
                            info.assetNames[i] = build.assetNames[i].Substring(len);
                            //builder.AppendLine($"   assetNames: {build.assetNames[i]}");
                        }
                    }
                    bundleInfos.Add(info);
                }
            }
            buff.WriteInt(bundleInfos.Count);
            for (int i = 0; i < bundleInfos.Count; i++) {
                bundleInfos[i].Serializable(buff);
            }

            var savePath = Path.Combine(m_BuildBundleParam.updatePath,AppConst.Manifest);
            XFrame.FileUtil.Save(savePath,buff.Bytes);
            buff.Dispose();
            string json = JsonUtil.ToJson(bundleInfos);
            XFrame.FileUtil.Save(savePath + AppConst.JsonExt,json);
            return ReturnCode.Success;
        }

        private string GetBundleName(string name) {
            m_AssetInfos.assets.TryGetValue(name,out var asset);
            return asset?.hash;
        }
    }

    internal class BundleInfo {
        public string bundleName;
        public string[] assetNames;
        public string[] bundleDependencies;

        public void Serializable(ByteBuff byteBuff) {
            byteBuff.WriteString(bundleName);
            byteBuff.WriteStringArray(assetNames);
            byteBuff.WriteStringArray(bundleDependencies);
        }
        public void Deserializable(ByteBuff byteBuff) {
            bundleName = byteBuff.ReadString();
            assetNames = byteBuff.ReadStringArray();
            bundleDependencies = byteBuff.ReadStringArray();
        }

    }

}
