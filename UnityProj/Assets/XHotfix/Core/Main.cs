using XFramework;

namespace XHotfix {

    public static class Main {

        public static void Init() {
            XLog.Info("Hotfix Main Init");
            AppSetting.Init();
            PanelManager.Ins.Open<MainUIPanel>(() => {
                LaunchView.Ins.CloseUI();
            });
            XButton.OnPlayAudio += PlayAudio;
        }

        private static void InitOther() {
            //VButton.SetDefaultAudio("uibutton.wav");
            //VButton.OnPlayAudio += PlayAudio;
        }

        private static void PlayAudio(string name) {
            name = string.IsNullOrEmpty(name) ? AppSetting.DefClickAudio : name;
            AudioManager.Ins.PlayAudio(name);
        }
    }
}