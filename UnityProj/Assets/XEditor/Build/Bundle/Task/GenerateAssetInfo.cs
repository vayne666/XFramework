using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using XFrame;
using System.Globalization;
using System.Drawing.Drawing2D;

namespace XEditor {
    internal class GenerateAssetInfo : IBuildTask {

        public string[] blacklist = new string[] { "buildlogtep.json" };

        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;

        [InjectContext(ContextUsage.InOut)] IAssetInfos m_AssetInfos;

        public int Version => 1;

        public ReturnCode Run() {
            var root = m_BuildBundleParam.path;
            var files = FileUtil.GetFiles(root,"*.*",System.IO.SearchOption.AllDirectories);
            List<PathchFileInfo> fileinfos = new List<PathchFileInfo>();
            StringBuilder builder = new StringBuilder();
            var max = files.Length - 1;
            for (int i = 0; i < files.Length; i++) {
                var fullPath = files[i];
                var name = Path.GetFileName(fullPath);
                if (blacklist.Contains(name)) continue;
                name = Path.GetRelativePath(root,fullPath).Replace(@"\","/"); ;
                //AssetInfo info = new AssetInfo();
                //info.path = name;
                //info.hash = HashUtil.Md5ByFile(fullPath);
                //info.size = FileUtil.GetFileSize(fullPath);
                fileinfos.Add(new PathchFileInfo(name,HashUtil.Md5ByFile(fullPath),FileUtil.GetFileSize(fullPath)));
                //if (i != max) {
                //    builder.AppendLine($"{name}={info.hash}");
                //} else {
                //    builder.Append($"{name}={info.hash}");
                //}
                //m_AssetInfos.assets.Add(name,info);
            }
            PatchData pathData = new PatchData(fileinfos);
            var json = JsonUtil.ToJson(pathData);

            var savePath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version);
            FileUtil.Save(savePath,json);

            return ReturnCode.Success;
        }
    }
}
