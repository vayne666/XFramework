using UnityEngine;
using XFramework;

namespace XHotfix {
    public class AppSetting {

        public const string DefClickAudio = "Sound/UI/uibutton.wav";

        public static void Init() {
            XLog.Info("AppSetting Init");
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 45;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
