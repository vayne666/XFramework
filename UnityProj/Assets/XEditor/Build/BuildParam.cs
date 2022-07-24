using System;
using System.Collections.Generic;

namespace XEditor {
    public class BuildParam {
        private const char Flag = '-';

        protected Dictionary<string, string> inputParams = new Dictionary<string, string>();

        public BuildParam() {
            var args = System.Environment.GetCommandLineArgs();
            foreach (var item in args) {
                if (item.Contains(Flag)) {
                    var temp = item.Split(Flag);
                    inputParams[temp[0]] = temp[1];
                }
            }
        }
    }


    public class BuildAppParam : BuildParam { }

    public class BuildBundleParam {
        public string outputPath;
        public string bundleExt;
        public string updateTempPath;
        public string other;
        public BundleConfig config;
    }
}