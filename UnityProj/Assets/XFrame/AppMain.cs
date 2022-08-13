using System.Diagnostics;
using UnityEngine;

namespace XFrame {
    public class AppMain : MonoBehaviour, ILog {
        public string Tag => "AppMain";


        private void Awake() {
            this.LogInfo("Init Game");
            DontDestroyOnLoad(this);
            gameObject.AddComponent<XEngine>();
        }

        private void Start() {
            this.LogInfo(GameConfig.Instance.isHotUpdate ? "Start Update" : "Not Update");
            var go = XEngine.ResLoader.LoadAsset("Main/LoadingPanel.prefab");
            GameObject.Instantiate(go, UIRoot.RootCanvas.transform);
            Test();
        }

        private void StartUpdate() {
            // UPDATE
        }

        private void AfterUpdate() {
            //GO TO LOGIC
        }

        private System.Action onLog;
        private XEvent onLog1;

        private void Test() {
            onLog1 = new XEvent();
            //onLog1.Init();

            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();

            stopwatch.Restart();
            for (int i = 0; i < 10000; i++) {
                onLog1 += () => {
                    var t = i + 5;
                };
            }

            onLog1.Invoke();
            UnityEngine.Debug.Log(stopwatch.ElapsedMilliseconds);


            stopwatch.Restart();

            for (int i = 0; i < 10000; i++) {
                onLog += () => {
                    var t = i + 5;
                };
            }

            onLog.Invoke();
            UnityEngine.Debug.Log(stopwatch.ElapsedMilliseconds);
        }
    }
}