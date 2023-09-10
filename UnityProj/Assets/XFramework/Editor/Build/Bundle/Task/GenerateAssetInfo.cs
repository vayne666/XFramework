using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using XFramework;

namespace XFramework.Editor {
    internal class GenerateAssetInfo : IBuildTask {

        public string[] blacklist = new string[] { "buildlogtep.json" };

        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;

        [InjectContext(ContextUsage.InOut)] IAssetInfos m_AssetInfos;

        public int Version => 1;

        public ReturnCode Run() {
            var root = m_BuildBundleParam.path;
            var files = FileUtil.GetFiles(root,"*.*",System.IO.SearchOption.AllDirectories);
            List<PathchFileInfo> fileinfos = new List<PathchFileInfo>();
            var max = files.Length - 1;
            for (int i = 0; i < files.Length; i++) {
                var fullPath = files[i];
                var name = Path.GetFileName(fullPath);
                if (blacklist.Contains(name)) continue;
                name = Path.GetRelativePath(root,fullPath).Replace(@"\","/"); ;
                PathchFileInfo info = new() {
                    name = name,
                    hash = HashUtil.Md5ByFile(fullPath),
                    size = FileUtil.GetFileSize(fullPath)
                };
                fileinfos.Add(info);
                m_AssetInfos.files.Add(name,info);
            }
            PatchData pathData = new PatchData(fileinfos);
            var json = JsonUtil.ToJson(pathData);

            var savePath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version);
            FileUtil.Save(savePath,json);

            return ReturnCode.Success;
        }
    }
}
