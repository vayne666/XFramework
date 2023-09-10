using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Interfaces;
namespace XFramework.Editor {
    public class GerateAssetBundleBuild : IBuildTask {
        public int Version => 1;

        public ReturnCode Run() {
            return ReturnCode.Success;
        }
    }
}