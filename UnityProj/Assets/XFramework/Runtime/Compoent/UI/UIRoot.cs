using UnityEngine;

namespace XFramework {

    public enum SafeAreaFix {
        Any = 0,
        Horizontal,
        Vertical,
    }

    public class UIRoot : MonoBehaviour {
        public static Camera UICamera { get; private set; }
        public static Canvas RootCanvas { get; private set; }
        public static SafeAreaFix SafeAreaFix { get; private set; }
        public static Rect SafeArea { get; private set; }

        [SerializeField]
        private Camera uiCamera;
        [SerializeField]
        private Canvas rootCanvas;
        [SerializeField]
        private SafeAreaFix safeAreaFix;

        private void Awake() {
            UICamera = uiCamera;
            RootCanvas = rootCanvas;
            SafeAreaFix = safeAreaFix;
            SafeArea = NativeHelp.GetSafeArea();
            DontDestroyOnLoad(gameObject);
        }
    }
}