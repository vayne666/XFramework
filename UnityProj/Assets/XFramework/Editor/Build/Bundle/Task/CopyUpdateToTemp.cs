using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using XFramework;

namespace XFramework.Editor {
    internal class CopyUpdateToTemp : IBuildTask {


        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;
        string targetPath;
        public int Version => 1;

        public ReturnCode Run() {

            targetPath = Path.Combine(FileUtil.UnityProjParentPath,EditorConst.UpdateTempPath);
            FileUtil.DeleteDirectoryAllFile(targetPath);
            CopyFile(AppConst.VersionName);
            CopyFile(AppConst.PatchData);
            CopyFile(AppConst.Manifest);
            string destPath = Path.Combine(m_BuildBundleParam.updatePath,m_BuildBundleParam.version.ToString());
            var files = FileUtil.GetFiles(destPath,"*.*",SearchOption.AllDirectories);
            foreach (var item in files) {
                var name = Path.GetFileName(item);
                FileUtil.Copy(item,Path.Combine(targetPath,name));
            }
            return ReturnCode.Success;
        }


        private void CopyFile(string name) {
            var path = Path.Combine(m_BuildBundleParam.updatePath,name);
            FileUtil.Copy(path,Path.Combine(targetPath,name));
        }

    }
}
