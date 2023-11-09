using PlasticGui.WorkspaceWindow;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;
using XFramework;

namespace XFramework.Editor {
    /// <summary>
    /// 对比上一个版本生成更新
    /// </summary>
    internal class GenerateUpdate : IBuildTask {


        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;

        public int Version => 1;
        public ReturnCode Run() {

            var oldPath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version - 1);
            var lastPath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version);

            PatchData oldData = null;
            PatchData lastData = null;
            if (File.Exists(oldPath)) {
                oldData = XJsonUtil.ToObject<PatchData>(File.ReadAllText(oldPath));
            }
            lastData = XJsonUtil.ToObject<PatchData>(File.ReadAllText(lastPath));
            List<PathchFileInfo> files = new();
            if (lastData == null) return ReturnCode.SuccessNotRun;
            Dictionary<string,string> changeFiles = new();
            foreach (var file in lastData.files) {
                if (oldData == null || !oldData.IsExitFile(file.name,file.hash)) {
                    changeFiles.Add(file.name,file.hash);
                };
                files.Add(new PathchFileInfo(file.hash,file.hash,file.size));
            }
            if (changeFiles.Count <= 0) {
                Debug.LogError("no file updates");
                return ReturnCode.Canceled;
            }
            //add manifest
            var manifest = Path.Combine(m_BuildBundleParam.updatePath,AppConst.Manifest);
            var manifestSize = XFileUtil.GetFileSize(manifest);
            var manifestHash = HashUtil.Md5ByFile(manifest);
            files.Add(new PathchFileInfo(AppConst.Manifest,manifestHash,manifestSize));
            PatchData patchData = new PatchData(files);
            var json = XJsonUtil.ToJson(patchData);
            XFileUtil.Save(Path.Combine(m_BuildBundleParam.updatePath,AppConst.PatchData),json);
            string destPath = Path.Combine(m_BuildBundleParam.updatePath,m_BuildBundleParam.version.ToString());
            XFileUtil.DeleteDirectoryAllFile(destPath);  //先清空要拷贝去的目录
            foreach (var item in changeFiles) {
                var source = Path.Combine(m_BuildBundleParam.path,item.Key);
                //var target = Path.Combine(destPath,lastFiles[item]);
                var target = Path.Combine(destPath,item.Value);
                XFileUtil.Copy(source,target);
            }

            return ReturnCode.Success;
        }

    }
}
