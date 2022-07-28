using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

namespace XFrame {
    public class XRawImage : RawImage {
#if UNITY_EDITOR
        public bool isExport;
#endif
    }
}