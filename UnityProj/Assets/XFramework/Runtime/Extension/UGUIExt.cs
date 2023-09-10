using UnityEngine;
using UnityEngine.UI;

namespace XFramework {
    public static class UGUIExt {
        public static Color Gray = new Color(0.299f, 0.587f, 0.114f);

        private static Material grayMat;

        public static void SetGray(this Image image) {
            if (grayMat == null) {
                grayMat = GetGrayMat();
            }

            image.material = grayMat;
        }

        public static void SetUnGray(this Image image) {
            image.material = null;
        }

        private static Material GetGrayMat() {
            Shader shader = Shader.Find("Custom/UIGray");
            if (shader == null) {
                return null;
            }

            Material mat = new Material(shader);
            return mat;
        }
    }
}