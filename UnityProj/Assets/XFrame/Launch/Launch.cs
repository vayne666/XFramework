using UnityEngine;
namespace XFrame {
    public class Launch : MonoBehaviour, ILog {
        public string Tag => "Launch";


        private void Awake() {
            this.Info("Launch");
            DontDestroyOnLoad(this);
            gameObject.AddComponent<XEngine>();
        }

        private void Start() {
            //this.Info(ChannelConfig.Ins.Current.appDisplayName);
            HotfixManager.Ins.EnterHotfix();
        }

        private void OnDestroy() {

        }

        private void StartUpdate() {
            // UPDATE
        }

        private void AfterUpdate() {
            //GO TO LOGIC
        }

        private void Test() {

        }
    }


}