using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace XFrame {
    public class ResManifest : IResManifest {

        Dictionary<string, string> assetName2BundleName = new Dictionary<string, string>();
        Dictionary<string, string[]> bundleDependencies = new Dictionary<string, string[]>();

        public string GetBundleNameByAssetName(string assetName) {
            if (assetName2BundleName.TryGetValue(assetName, out var bundleName)) {
                return bundleName;
            } else {
                return string.Empty;
            }
            return String.Empty;
        }

        public string[] GetDependenciesByBundleName(string bundleName) {
            return null;
        }
    }

    public class BundleInfo {
        public string bundleName;
        public string[] assetNames;
        public string[] bundleDependencies;

        public void Serializable(ByteBuff byteBuff) {
            byteBuff.WriteString(bundleName);
            byteBuff.WriteStringArray(assetNames);
            byteBuff.WriteStringArray(bundleDependencies);
        }
    }

}
