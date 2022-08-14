namespace XFrame {
    public class VersionData {
        public int appVersion;
        public int resVersion;

        public VersionData() {
            appVersion = 1;
            resVersion = 0;
        }

        public VersionData(string text) {
            var strs = text.Split('.');
            int.TryParse(strs[0], out appVersion);
            int.TryParse(strs[1], out resVersion);
        }

        public override string ToString() {
            return appVersion + "." + resVersion;
        }
    }
}
