using System;
using UnityEngine;

namespace XFrame {
    public class AppMain : MonoBehaviour, ILog {
        public string Tag => "AppMain";

        private void Awake() {
            DontDestroyOnLoad(this);
            XLog.logLevel = GameConfig.Instance.logLevel;
            XLog.EnableLog(GameConfig.Instance.logLevel != LogLevel.None);
        }

        private void Start() {
            this.LogInfo("Init Game");
        }
    }
}