using System.IO;
using System.Reflection;
//using ILRuntime.Runtime;
using UnityEngine;

namespace XFrame {
    public class HotfixManager : Singleton<HotfixManager>, ILog {
        public string Tag => "HotfixManager";

        private const string HotfixEntryClass = "XHotfix.Main";

        private const string HotfixEntryMethod = "Init";

        private bool isDebug;
        //private ILRuntime.Runtime.Enviorment.AppDomain appDomain;
        public void EnterHotfix() {
            TextAsset dll = XEngine.ResLoader.LoadAsset(AppConst.DllPath) as TextAsset;
            if (dll == null) {
                this.Error("load dll error");
                return;
            }
            byte[] bytes = dll.bytes;
            XEngine.ResLoader.UnLoadAsset(AppConst.DllPath);
            StartByMono(bytes);
        }

        private void LoadHotfix() {

        }

        private void StartByMono(byte[] dll) {
            this.Info("start mode: ==== Mono ====");
            var assembly = Assembly.Load(dll, LoadPdb());
            var methodInfo = assembly.GetType(HotfixEntryClass).GetMethod(HotfixEntryMethod);
            methodInfo?.Invoke(null, new object[methodInfo.GetParameters().Length]);
        }

        private void StartByIlRuntime(byte[] dll) {
//            this.Info("start mode: ==== ILRuntime ====");

//            var dllStream = new MemoryStream(dll);
//            var pdbStream = isDebug ? new MemoryStream(LoadPdb()) : null;
//            appDomain = new ILRuntime.Runtime.Enviorment.AppDomain(ILRuntimeJITFlags.JITOnDemand);
//            this.appDomain.LoadAssembly(dllStream, pdbStream, new ILRuntime.Mono.Cecil.Pdb.PdbReaderProvider());
//#if DEBUG && (UNITY_EDITOR || UNITY_ANDROID || UNITY_IPHONE)
//            //由于Unity的Profiler接口只允许在主线程使用，为了避免出异常，需要告诉ILRuntime主线程的线程ID才能正确将函数运行耗时报告给Profiler
//            appDomain.UnityMainThreadID = System.Threading.Thread.CurrentThread.ManagedThreadId;
//#endif
//            //ILHelper.InitILRuntime(appDomain);
//            var methodInfo = appDomain.GetType(HotfixEntryClass).GetMethod(HotfixEntryMethod, 0);
//            this.appDomain.Invoke(methodInfo, null, null);
//            if (isDebug) {
//                appDomain.DebugService.StartDebugService(56000);
//            }

        }


        private byte[] LoadPdb() {
            TextAsset pdb = XEngine.ResLoader.LoadAsset(AppConst.PdbPath) as TextAsset;
            byte[] pdbBytes = pdb.bytes;
            XEngine.ResLoader.UnLoadAsset(AppConst.PdbPath);
            return pdbBytes;
        }

        public override void Init() {
            
        }
    }
}
