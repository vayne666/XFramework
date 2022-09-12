using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace XFrame {
    public class XEngine : MonoBehaviour, ILog {
        public string Tag => "XEngine";
        public static IResLoader ResLoader { get; private set; }

        private static SynchronizationContext mainThreadContext;

        private void Awake() {
            Init();
        }

        private void Init() {
            mainThreadContext = SynchronizationContext.Current;
            XLog.LogLevel = GameConfig.Instance.logLevel;
            ResLoader = ResManager.Init();
        }

        private void Update() {
            ResLoader.Tick();
        }



        private void InitRes() {

        }




        #region MainThred

        public static void RunInMainThread(Action callBack) {
            mainThreadContext.Send((t) => { callBack?.Invoke(); }, null);
        }

        public static void RunInMainThread<T>(Action<T> callBack, T arg) {
            mainThreadContext.Send((t) => { callBack?.Invoke(arg); }, null);
        }

        public static void RunInMainThread<T, T1>(Action<T, T1> callBack, T arg, T1 arg1) {
            mainThreadContext.Send((t) => { callBack?.Invoke(arg, arg1); }, null);
        }

        #endregion
    }
}