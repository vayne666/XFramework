using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace XFrame {
    public class XEngine : MonoBehaviour {
        private static SynchronizationContext mainThreadContext;

        public static void Init() {
            mainThreadContext = SynchronizationContext.Current;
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