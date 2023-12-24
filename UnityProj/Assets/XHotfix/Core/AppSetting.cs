using UnityEngine;
using XFramework;

namespace XHotfix {
    public class AppSetting {

        public const string DefClickAudio = "Sound/UI/uibutton.wav";

        public static void Init() {
            XLog.Info("AppSetting Init");
            QualitySettings.vSyncCount = 0;
            SetFrameRate(60);
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        public static void SetFrameRate(int fps) {
            Application.targetFrameRate = fps;
        }
    }
}
