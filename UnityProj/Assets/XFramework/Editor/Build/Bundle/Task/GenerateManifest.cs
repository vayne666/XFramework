using System.Collections.Generic;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Content;
using XFramework;
using LogLevel = UnityEditor.Build.Pipeline.Interfaces.LogLevel;
using static UnityEditor.Progress;
using System.IO;

namespace XFramework.Editor {
    internal class GenerateManifest : IBuildTask {
        public int Version => 1;
        [InjectContext(ContextUsage.In)] IBundleBuildContent m_BuildContent;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;
        [InjectContext(ContextUsage.In,true)] IBundleBuildResults m_BuildResults;
        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;
        [InjectContext(ContextUsage.In)] IAssetInfos m_AssetInfos;
        public ReturnCode Run() {

            List<BundleInfo> bundleInfos = new List<BundleInfo>();
            List<PathchFileInfo> rawFiles = new List<PathchFileInfo>();
            //ByteBuff buff = new ByteBuff(new System.IO.MemoryStream());
            var len = m_BuildBundleParam.bundleLayout.prefixPath.Length;
            foreach (var item in m_BuildResults.BundleInfos) {
                if (m_BuildBundleParam.bundleLayout.addressBuilds.TryGetValue(item.Key,out var build)) {
                    BundleInfo info = new() {
                        //bundleName = GetBundleName(item.Key),
                        bundleName = m_AssetInfos.GetFileInfoByName(item.Key).hash,
                    };
                    if (item.Value.Dependencies != null) {

                        info.bundleDependencies = new string[item.Value.Dependencies.Length];
                        for (int i = 0; i < item.Value.Dependencies.Length; i++) {
                            //info.bundleDependencies[i] = GetBundleName(item.Value.Dependencies[i]);
                            info.bundleDependencies[i] = m_AssetInfos.GetFileInfoByName(item.Value.Dependencies[i]).hash;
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
            //buff.WriteInt(bundleInfos.Count);
            //for (int i = 0; i < bundleInfos.Count; i++) {
            //    bundleInfos[i].Serializable(buff);
            //}

            foreach (var item in m_BuildBundleParam.bundleLayout.rawAsset) {
                var name = item.Substring(len);
                var info = m_AssetInfos.GetFileInfoByName(name);
                if (info != null) {
                    rawFiles.Add(info);
                }
            }

            WriteBuff(bundleInfos,rawFiles);
            var savePath = Path.Combine(m_BuildBundleParam.updatePath,AppConst.Manifest);
            //XFramework.FileUtil.Save(savePath,buff.Bytes);
            //buff.Dispose();
            string json = XJsonUtil.ToJson(bundleInfos);
            string json1 = XJsonUtil.ToJson(rawFiles);
            json = $"{json}\n{json1}";
            XFramework.XFileUtil.Save(savePath + AppConst.JsonExt,json);
            return ReturnCode.Success;
        }

        private string GetBundleName(string name) {
            m_AssetInfos.files.TryGetValue(name,out var asset);
            return asset?.hash;
        }

        private void WriteBuff(List<BundleInfo> bundleInfos,List<PathchFileInfo> rawFiles) {
            ByteBuff buff = new ByteBuff(new System.IO.MemoryStream());
            buff.WriteInt(bundleInfos.Count);
            buff.WriteInt(rawFiles.Count);
            for (int i = 0; i < bundleInfos.Count; i++) {
                bundleInfos[i].Serializable(buff);
            }
            for (int i = 0; i < rawFiles.Count; i++) {
                var item = rawFiles[i];
                buff.WriteString(item.name);
                buff.WriteString(item.hash);
            }
            var savePath = Path.Combine(m_BuildBundleParam.updatePath,AppConst.Manifest);
            XFramework.XFileUtil.Save(savePath,buff.Bytes);
            buff.Dispose();
        }


        //private void Init()
    }

    internal class Manifest {
        public Dictionary<string,string> rawAssets;
        public List<BundleInfo> bundleInfos;
        public Manifest() { }
        public Manifest(Dictionary<string,string> rawAssets,List<BundleInfo> bundleInfos) {
            this.rawAssets = rawAssets;
            this.bundleInfos = bundleInfos;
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
