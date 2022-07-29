using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace XFrame {
    public interface IResManifest {
        bool GetBundleNameByAssetName(string assetName, out string BundleName);
        string[] GetDependenciesByBundleName(string bundleName);
    }
}