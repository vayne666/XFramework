using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XFrame;

namespace XEditor {
    public class VersionTools {
        public static VersionCode GetVersionCode(string channel) {
            string path = EditorUtil.AssetParentPath + EditorConst.UpdatepDirectory + channel + "/" + AppConst.VersionName;
            var text = FileUtil.ReadAllText(path);
            if (string.IsNullOrEmpty(text)) {
                return default;
            } else {
                int num = int.Parse(text);
                return new VersionCode(num);
            }
        }
    }
}
