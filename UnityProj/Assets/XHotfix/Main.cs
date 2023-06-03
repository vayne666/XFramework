using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XFrame;
namespace XHotfix {
    public static class Main {
        public static void Init() {
            XLog.Info("Hotfix Main Init");
            AppSetting.Init();
        }


        private static void InitOther() {
            //VButton.SetDefaultAudio("uibutton.wav");
            //VButton.OnPlayAudio += PlayAudio;
        }
    }
}
