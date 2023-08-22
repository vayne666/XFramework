using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

namespace XFrame {
    public class XEngine : MonoBehaviour, ILog {
        public string Tag => "XEngine";
        public static IResLoader ResLoader { get; private set; }
        public static Tick Tick { get; private set; }
        private static SynchronizationContext mainThreadContext;
        private static readonly List<ITick> ticks = new List<ITick>();

        private void Awake() {
            Init();
        }

        private void Init() {
            this.Info("Init");
            mainThreadContext = SynchronizationContext.Current;
            XLog.LogType = GameConfig.Ins.logType;
            Tick = new Tick();
            InitRes();
            InitModule();
        }

        private void InitRes() {
#if UNITY_EDITOR
            if (GameConfig.Ins.isEditorAsset) {
                ResLoader = new EditorLoader();
            } else {
                ResLoader = new RuntimeLoader();
            }
#else
            ResLoader = new RuntimeLoader();
#endif
            ResLoader.Init();
        }

        private void InitModule() {
        }

        private void Update() {
            ResLoader.Tick();
            Tick.Update();
            for (int i = 0; i < ticks.Count; i++) {
                try {
                    ticks[i].Tick();
                } catch (Exception ex) {
                    this.Error($"Tick Exception Tick:{ticks[i].GetType().FullName} Message:{ex.Message}");
                }

            }
        }

        private void FixedUpdate() {
            Tick.FixedUpdate();
        }

        public static void RegisterTick(ITick tick) {
            ticks.Add(tick);
        }

        public static void RemoveTcik(ITick tick) {
            ticks.Remove(tick);
        }


        #region MainThred

        public static void RunInMainThread(Action callBack) {
            mainThreadContext.Send((t) => { callBack?.Invoke(); },null);
        }

        public static void RunInMainThread<T>(Action<T> callBack,T arg) {
            mainThreadContext.Send((t) => { callBack?.Invoke(arg); },null);
        }

        public static void RunInMainThread<T, T1>(Action<T,T1> callBack,T arg,T1 arg1) {
            mainThreadContext.Send((t) => { callBack?.Invoke(arg,arg1); },null);
        }

        #endregion


        #region Event

        #endregion


        private void OnApplicationFocus(bool focus) {

        }

        private void OnApplicationPause(bool pause) {

        }
    }



}