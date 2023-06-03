using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;
using XFrame;

namespace XEditor {
    /// <summary>
    /// 对比上一个版本生成更新
    /// </summary>
    internal class GenerateUpdate : IBuildTask {


        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;

        public int Version => 1;

        public ReturnCode Run() {

            var oldPath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version - 1);
            var lastPath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version);

            var oldFiles = GetAssetInfos(oldPath);
            var lastFiles = GetAssetInfos(lastPath);

            if (lastFiles == null) return ReturnCode.SuccessNotRun;
            List<string> changeFiles = new List<string>();
            StringBuilder builder = new StringBuilder();
            foreach (var file in lastFiles) {
                string md5 = string.Empty;
                if (oldFiles != null && oldFiles.TryGetValue(file.Key,out md5)) {
                    if (md5 != file.Value) changeFiles.Add(file.Key);
                } else {
                    changeFiles.Add(file.Key);
                }
                var size = FileUtil.GetFileSize(Path.Combine(m_BuildBundleParam.path,file.Key));
                builder.AppendLine($"{file.Value}={size}");

            }
            if (changeFiles.Count <= 0) {
                Debug.LogError("no file updates");
                return ReturnCode.Canceled;
            }
            builder.Remove(builder.Length - 2,2);
            FileUtil.Save(Path.Combine(m_BuildBundleParam.updatePath,AppConst.PatchData),builder.ToString());
            string destPath = Path.Combine(m_BuildBundleParam.updatePath,m_BuildBundleParam.version.ToString());

            foreach (var item in changeFiles) {
                var source = Path.Combine(m_BuildBundleParam.path,item);
                var target = Path.Combine(destPath,lastFiles[item]);
                FileUtil.Copy(source,target);
            }

            return ReturnCode.Success;
        }

        private Dictionary<string,string> GetAssetInfos(string path) {
            if (File.Exists(path)) {
                var lines = File.ReadLines(path);
                Dictionary<string,string> files = new Dictionary<string,string>();
                foreach (var line in lines) {
                    var strs = line.Split('=');
                    files[strs[0]] = strs[1];
                }
                return files;
            }

            return null;
        }


    }
}
