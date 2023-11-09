using UnityEngine;
using XFramework;

namespace XHotfix {

    public static class Main {

        public static void Init() {
            XLog.Info("Hotfix Main Init");
            AppSetting.Init();
            InitOther();
            InitLogic();
            var types = typeof(Main).Assembly.GetTypes();
            foreach (var type in types) {

            }
        }

        private static void InitOther() {
            //VButton.SetDefaultAudio("uibutton.wav");
            //VButton.OnPlayAudio += PlayAudio;
            ConfigManifest.Init();
            ConfigManifest.OnLoadTable = OnLoadTable;
            XButton.OnPlayAudio = PlayAudio;
        }
        private static void InitLogic() {
            GameManager.Ins.Init().StartGameNext();
            PanelManager.Ins.Open<MainUIPanel>(() => {
                LaunchView.Ins.CloseUI();
            });
        }

        private static byte[] OnLoadTable(string name) {
            return XEngine.ResLoader.Load<TextAsset>($"Config/{name}.bytes").bytes;
        }

        private static void PlayAudio(string name) {
            name = string.IsNullOrEmpty(name) ? AppSetting.DefClickAudio : name;
            AudioManager.Ins.PlayAudio(name);
        }

    }
}