using System.IO;
using XFrame;
namespace XEditor {
    public class BuildTools {
        public static void BuildAppBySetting() { }

        public static void BuildAppByCommand() { }

        public static void BuildBundleBySetting() { }

        public static void BuildBundleByCommand() { }







        #region Version




        public static VersionCode GetVersionCode(string channel) {
            string path = EditorUtil.AssetParentPath + EditorConst.UpdatepDirectory + channel + "/" + AppConst.VersionName;
            if (File.Exists(path)) {
                var text = File.ReadAllText(path);
                int num = int.Parse(text);
                return new VersionCode(num);
            }
            return default;
        }

        public static VersionData GetVersionData(string channel) {
            string path = EditorUtil.AssetParentPath + EditorConst.UpdatepDirectory + channel + "/" + AppConst.VersionName;
            if (File.Exists(path)) {
                var text = File.ReadAllText(path);
                VersionData versionData = new VersionData(text);
                return versionData;
            }
            return null;
        }

        public static byte[] GetOldFileVerData(string channel, bool isRebuild, bool isForce) {
            var curVer = GetVersionCode(channel);
            if (curVer.version != 0) {
                //上一个是个大版本，找上个大版本最后一个小版本
                if (curVer.SmallValue == 0) {

                } else {
                    return GetFileVerData(channel, (curVer.version - 1).ToString());
                }
            }

            return null;

        }

        public static byte[] GetFileVerData(string channel, string ver) {

            string path = EditorUtil.AssetParentPath + EditorConst.UpdatepDirectory + channel + "/" + ver + AppConst.FileVerData;
            if (File.Exists(path)) return File.ReadAllBytes(path);
            return null;
        }

        #endregion
    }
}