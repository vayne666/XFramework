using System.Collections.Generic;
using UnityEngine;
namespace XFrame {
    public class AppMain : MonoBehaviour, ILog {
        public string Tag => "AppMain";


        private void Awake() {
            this.Info("Init Game");
            DontDestroyOnLoad(this);
            gameObject.AddComponent<XEngine>();
        }

        private void Start() {
            //this.Info(GameConfig.Instance.isHotUpdate ? "Start Update" : "Not Update");
            //var go = XEngine.ResLoader.LoadAsset("Main/LoadingPanel.prefab");
            //GameObject.Instantiate(go, UIRoot.RootCanvas.transform);
        }

        void Update() {

            Test();
        }

        private void StartUpdate() {
            // UPDATE
        }

        private void AfterUpdate() {
            //GO TO LOGIC
        }



        private void Test() {
            //UnityEngine.Profiling.Profiler.BeginSample("dic");
            Dictionary<TestEnum, int> datas = new Dictionary<TestEnum, int>(2);
            datas.Add(TestEnum.None, 2);
            datas.Add(TestEnum.None1, 2);
            //UnityEngine.Profiling.Profiler.EndSample();
        }
    }

    public enum TestEnum {
        None,
        None1,
        None2,
    }
}