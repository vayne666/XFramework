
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
            //var ab = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/cube1.bundle");
            //var go = ab.LoadAsset<GameObject>("Prefab/Cube1");
            //GameObject.Instantiate(go).name = "11111";
            Debug.Log($"start load:{Time.frameCount}");
            AssetBundleCreateRequest req = AssetBundle.LoadFromFileAsync(Application.streamingAssetsPath + "/cube1.bundle");
            req.completed += Req_completed;
            var ab = req.assetBundle;

        }

        private void Req_completed(AsyncOperation obj) {
            Debug.Log($"end load:{Time.frameCount}");
            AssetBundleCreateRequest req = obj as AssetBundleCreateRequest;
            var go = req.assetBundle.LoadAsset<GameObject>("Prefab/Cube1");
            GameObject.Instantiate(go).name = "11111";
        }
    }
}