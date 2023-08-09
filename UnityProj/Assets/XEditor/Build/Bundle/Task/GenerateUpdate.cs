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
using XFrame;

namespace XEditor {
    /// <summary>
    /// 对比上一个版本生成更新
    /// </summary>
    internal class GenerateUpdate : IBuildTask {


        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;

        public int Version => 1;

        public ReturnCode Run1() {

            var oldPath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version - 1);
            var lastPath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version);

            var oldFiles = GetAssetInfos(oldPath);
            var lastFiles = GetAssetInfos(lastPath);

            List<PathchFileInfo> files = new List<PathchFileInfo>();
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
                //if (Path.GetExtension(file.Key) == EditorConst.BundleExt) {
                //    //builder.AppendLine($"{file.Value}={size}");

                //} else {
                //    builder.AppendLine($"{file.Key}={size}");
                //}
                files.Add(new PathchFileInfo(file.Value,file.Value,size));


            }
            if (changeFiles.Count <= 0) {
                Debug.LogError("no file updates");
                return ReturnCode.Canceled;
            }

            //add manifest
            var manifest = Path.Combine(m_BuildBundleParam.updatePath,AppConst.Manifest);
            var manifestSize = FileUtil.GetFileSize(manifest);
            var manifestHash = HashUtil.Md5ByFile(manifest);
            files.Add(new PathchFileInfo(AppConst.Manifest,manifestHash,manifestSize));
            //builder.AppendLine($"{AppConst.Manifest}={manifestSize}");

            //builder.Remove(builder.Length - 2,2);
            PatchData patchData = new PatchData();
            patchData.files = files;
            var json = JsonUtil.ToJson(patchData);
            //FileUtil.Save(Path.Combine(m_BuildBundleParam.updatePath,AppConst.PatchData),builder.ToString());
            FileUtil.Save(Path.Combine(m_BuildBundleParam.updatePath,AppConst.PatchData),json);
            string destPath = Path.Combine(m_BuildBundleParam.updatePath,m_BuildBundleParam.version.ToString());
            FileUtil.DeleteDirectoryAllFile(destPath);  //先清空要拷贝去的目录
            foreach (var item in changeFiles) {
                var source = Path.Combine(m_BuildBundleParam.path,item);
                var target = Path.Combine(destPath,lastFiles[item]);
                FileUtil.Copy(source,target);
            }

            return ReturnCode.Success;
        }


        public ReturnCode Run() {

            var oldPath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version - 1);
            var lastPath = m_BuildBundleParam.GetBundleInfoPath(m_BuildBundleParam.version);

            PatchData oldData = null;
            PatchData lastData = null;
            if (File.Exists(oldPath)) {
                oldData = JsonUtil.ToObject<PatchData>(File.ReadAllText(oldPath));
            }
            lastData = JsonUtil.ToObject<PatchData>(File.ReadAllText(lastPath));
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
            var manifestSize = FileUtil.GetFileSize(manifest);
            var manifestHash = HashUtil.Md5ByFile(manifest);
            files.Add(new PathchFileInfo(AppConst.Manifest,manifestHash,manifestSize));
            PatchData patchData = new PatchData(files);
            var json = JsonUtil.ToJson(patchData);
            FileUtil.Save(Path.Combine(m_BuildBundleParam.updatePath,AppConst.PatchData),json);
            string destPath = Path.Combine(m_BuildBundleParam.updatePath,m_BuildBundleParam.version.ToString());
            FileUtil.DeleteDirectoryAllFile(destPath);  //先清空要拷贝去的目录
            foreach (var item in changeFiles) {
                var source = Path.Combine(m_BuildBundleParam.path,item.Key);
                //var target = Path.Combine(destPath,lastFiles[item]);
                var target = Path.Combine(destPath,item.Value);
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
