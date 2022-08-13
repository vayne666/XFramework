using UnityEngine;

namespace XFrame {
    public interface IBundleCreator {
        AssetBundle CreateBundle(string bundleName);
        AssetBundleRequest CreateBundleAsync(string bundleName);
    }
}