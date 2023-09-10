namespace XFramework {
    /// <summary>
    /// 第一位为强制更新版本，低于此版本跳转去商店更新
    /// 第二位为非强制更新版本，高版本API需要判断此版本来决定是否调用
    /// 第三位为资源版本
    /// </summary>
    public class VersionData {
        public int appBaseVersion;
        public int appVersion;
        public int resVersion;

        public VersionData() {
            appBaseVersion = 1;
            appVersion = 1;
            resVersion = 0;
        }

        public VersionData(string text) {
            var strs = text.Split('.');
            int.TryParse(strs[0],out appBaseVersion);
            int.TryParse(strs[1],out appVersion);
            int.TryParse(strs[2],out resVersion);
        }

        public override string ToString() {
            return $"{appBaseVersion}.{appVersion}.{resVersion}";
        }
    }
}
