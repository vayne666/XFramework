using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using UnityEngine;

namespace XFramework {

    public class XEngine : MonoBehaviour, ILog {
        public string Tag => "XEngine";
        public static IResLoader ResLoader { get; private set; }
        public static Tick Tick { get; private set; }

        private static SynchronizationContext mainThreadContext;
        private static readonly Dictionary<string,IManager> managers = new();

        private void Awake() {
            Init();
        }

        private void Update() {
            ResLoader.Tick();
            Tick.Update();
        }

        private void FixedUpdate() {
            Tick.FixedUpdate();
        }

        private void Init() {
            this.Info("Init");
            mainThreadContext = SynchronizationContext.Current;
            XLog.LogType = GameConfig.Ins.logType;
            Tick = new Tick();
            InitRes();
            InitManager();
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

        private void InitManager() {
            Type ins = typeof(IManager);
            var types = ins.Assembly.GetTypes();
            foreach (var item in types) {
                if (ins.IsAssignableFrom(item) && item.GetCustomAttribute<ManagerAttribute>() != null) {
                    IManager manager = (IManager)Activator.CreateInstance(item);
                    manager.OnCreate();
                    managers[item.FullName] = manager;
                    this.Info($"Auto Create Manager:{item.Name}");
                }
            }
        }

        public static T CreateManager<T>() where T : IManager, new() {
            var name = typeof(T).FullName;
            if (!managers.TryGetValue(name,out var manager)) {
                manager = new T();
                manager.OnCreate();
                managers.Add(name,manager);
            }
            return (T)manager;
        }

        public static T GetManager<T>() where T : IManager, new() {
            var name = typeof(T).FullName;
            managers.TryGetValue(name,out var manager);
            return (T)manager;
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

        #endregion MainThred

        private void OnApplicationFocus(bool focus) {
        }

        private void OnApplicationPause(bool pause) {
        }

        public static void Quit(int exitCode = 0) {
#if UNITY_EDITOR
            if (Application.isPlaying) {
                UnityEditor.EditorApplication.isPlaying = false;
            }
#else
            Application.Quit(exitCode);
#endif
        }
    }
}