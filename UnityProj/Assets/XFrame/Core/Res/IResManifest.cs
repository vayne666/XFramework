using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {
    public interface IResManifest {
        void Init();
        string GetBundleNameByAssetName(string assetName);
        string[] GetDependenciesByBundleName(string bundleName);
    }
}