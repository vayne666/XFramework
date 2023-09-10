namespace XFramework {

    public interface IResManifest {

        bool IsExist(string assetName);

        void LoadLocalManifest();

        string GetBundleName(string assetName);

        string[] GetDependencies(string bundleName);
    }
}