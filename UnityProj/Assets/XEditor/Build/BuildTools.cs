using System.IO;
using XFrame;
namespace XEditor {
    public class BuildTools {
        public static void BuildAppBySetting() { }

        public static void BuildAppByCommand() { }

        public static void BuildBundleBySetting() { }

        public static void BuildBundleByCommand() { }


        public static VersionCode GetVersionCode(string channel) {
            string path = EditorUtil.AssetParentPath + EditorConst.UpdatepDirectory + channel + "/" + AppConst.VersionName;
            if (File.Exists(path)) {
                var text = File.ReadAllText(path);
                int num = int.Parse(text);
                return new VersionCode(num);
            }
            return default;
        }

        public static byte[] GetFileVerData(string channel, string ver) {

            string path = EditorUtil.AssetParentPath + EditorConst.UpdatepDirectory + channel + "/" + ver + AppConst.FileVerData;
            if (File.Exists(path)) return File.ReadAllBytes(path);
            return null;
        }


    }
}