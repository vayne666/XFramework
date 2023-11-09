using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using XFramework;
namespace XFramework.Editor {
    internal class GenerateVersionData : IBuildTask {
        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;

        public int Version => 1;

        public ReturnCode Run() {

            var path = Path.Combine(m_BuildBundleParam.updatePath,AppConst.VersionName);
            VersionData versionData;
            if (File.Exists(path)) {
                versionData = new VersionData(File.ReadAllText(path));
            } else {
                versionData = new VersionData();
            }
            versionData.resVersion = m_BuildBundleParam.version;
            XFileUtil.Save(path,versionData.ToString());

            return ReturnCode.Success;
        }
    }
}
