using System.Collections.Generic;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;

namespace XFramework.Editor {
    internal class WriteBundleLayout : IBuildTask {
        public int Version => 1;
        [InjectContext(ContextUsage.In,true)] IBundleBuildResults m_BuildResults;
        public ReturnCode Run() {


            return ReturnCode.Success;
        }
    }
}
