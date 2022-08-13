using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XFrame {
    public class ResManager {
        public static IResLoader ResLoader { get; private set; }

        public static IResLoader Init() {
#if UNITY_EDITOR
            if (GameConfig.Instance.isEditorAsset) {
                ResLoader = new EditorLoader();
            } else {
                ResLoader = new RuntimeLoader();
            }
#else
            ResLoader = new RuntimeLoader();
#endif
            ResLoader.Init();
            return ResLoader;
        }
    }
}