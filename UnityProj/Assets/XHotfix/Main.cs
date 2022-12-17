using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XFrame;
namespace XHotfix {
    public static class Main {
        public static void Init() {
            XLog.Info("Init Hotfix Main");
            InitAppSetting();
        }


        private static void InitAppSetting() {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 45;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private static void InitOther() {
            //VButton.SetDefaultAudio("uibutton.wav");
            //VButton.OnPlayAudio += PlayAudio;
        }
    }
}
