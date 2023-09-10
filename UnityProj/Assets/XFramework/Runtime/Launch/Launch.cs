using UnityEngine;

namespace XFramework {

    public class Launch : MonoBehaviour, ILog {
        public string Tag => nameof(Launch);

        public GameObject LogPanel;

        private void Awake() {
            DontDestroyOnLoad(this);
            this.Info($"Channel:{ChannelConfig.Ins.Current.channelName} Language:{GameConfig.Ins.language}");
            if (GameConfig.Ins.isLogPanel && LogPanel != null && !SystemUtil.IsEditor()) {
                Instantiate(LogPanel);
            }
            gameObject.AddComponent<XEngine>();
            //I18nManager.Ins.Init();
            LoadInitAsset();
        }

        private void Start() {
            TestTick();
            LaunchView.Ins.ShowLoading();
            LaunchView.Ins.SetLoadingMessage("Init_Init");
            this.Info($"Update Mode:{GameConfig.Ins.updateMode}");
            switch (GameConfig.Ins.updateMode) {
                case UpdateMode.None:
                    if (GameConfig.Ins.fakerLoading > 0) {
                        LaunchView.Ins.ShowFakerLoading(AfterUpdate);
                    } else {
                        AfterUpdate();
                    }
                    break;

                case UpdateMode.Init:
                    StartUpdate();
                    break;

                case UpdateMode.Play:
                    break;

                default:
                    break;
            }
        }

        private void OnDestroy() {
        }

        private void StartUpdate() {
            // UPDATE
            VersionMgr.Ins.onComplete = AfterUpdate;
            VersionMgr.Ins.onProgress = OnUpdateProgress;
            VersionMgr.Ins.onError = OnUpdateError;
            VersionMgr.Ins.onStatusChange = OnUpdateStatusChange;
            VersionMgr.Ins.StartUpdate();
        }

        private void AfterUpdate() {
            SceneMgr.Ins.LoadScene("Scene/map1.unity");
            HotfixManager.Ins.EnterHotfix();
        }

        /// <summary>
        /// 初始化必备的资源
        /// </summary>
        private void LoadInitAsset() {
            var tmpSetting = XEngine.ResLoader.Load<TMPro.TMP_Settings>(AppConst.TmpSettingPath);
            TextMeshProUtil.SetTmpSettings(tmpSetting);
        }

        private void Exit() {
            Application.Quit();
        }

        #region UPDATE EVENT

        private void OnForceUpdate() {
            //go to store
        }

        private void OnUpdateError(UpdateErrorType errorType) {
            switch (errorType) {
                case UpdateErrorType.NotNetWork:
                    LaunchView.Ins.ShowDialog("Version_NotNetWork",Application.Quit);
                    break;

                case UpdateErrorType.NetworkError:
                    LaunchView.Ins.ShowDialog("Version_NetworkError",Application.Quit);
                    break;

                case UpdateErrorType.SaveFileError:
                    LaunchView.Ins.ShowDialog("Version_SaveFileError",Application.Quit);
                    break;
            }
        }

        private void OnUpdateStatusChange(UpdateStatus updateStatus) {
            if (updateStatus != UpdateStatus.None && updateStatus != UpdateStatus.UpdateFailed) {
                LaunchView.Ins.SetLoadingMessage(updateStatus.ToString());
            }
        }

        private void OnUpdateProgress(long cur,long total) {
            LaunchView.Ins.SetLoadingProgress(cur,total);
        }

        #endregion UPDATE EVENT

        public void TestTick() {
        }
    }
}