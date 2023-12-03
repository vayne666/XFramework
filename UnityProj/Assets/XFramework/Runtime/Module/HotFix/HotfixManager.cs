using System.Linq;
using System.Reflection;
using UnityEngine;

namespace XFramework {

    [Manager]
    public class HotfixManager : Manager<HotfixManager>, IManager, ILog {
        public string Tag => nameof(HotfixManager);

        private const string HotfixEntryClass = "XHotfix.Main";
        private const string HotfixEntryMethod = "Init";
        private const string HotfixAssemblyName = "XHotfix";
        private bool isDebug;

        public void OnCreate() {
        }

        public void EnterHotfix() {
            if (SystemUtil.IsEditor() || GameConfig.Ins.hotfixMode == HotfixMode.None) {
                StartByDefault();
            } else {
                StartByHybird();
            }
        }

        private void StartByDefault() {
            this.Info("start mode: ==== Default ====");
            var assembly = System.AppDomain.CurrentDomain.GetAssemblies().First(t => t.GetName().Name == HotfixAssemblyName);
            RunHotFixMain(assembly);
        }

        private void StartByHybird() {
            this.Info("start mode: ==== Hybird ====");
            TextAsset textAsset = XEngine.ResLoader.Load(AppConst.DllPath) as TextAsset;
            if (textAsset == null) {
                this.Error("load dll error");
                return;
            }
            byte[] bytes = textAsset.bytes;
            XEngine.ResLoader.UnLoad(AppConst.DllPath);
            var assembly = Assembly.Load(bytes);
            RunHotFixMain(assembly);
        }

        private byte[] LoadPdb() {
            TextAsset pdb = XEngine.ResLoader.Load(AppConst.PdbPath) as TextAsset;
            byte[] pdbBytes = pdb.bytes;
            XEngine.ResLoader.UnLoad(AppConst.PdbPath);
            return pdbBytes;
        }

        private void RunHotFixMain(Assembly assembly) {
            if (assembly != null) {
                var methodInfo = assembly.GetType(HotfixEntryClass).GetMethod(HotfixEntryMethod);
                methodInfo?.Invoke(null,new object[methodInfo.GetParameters().Length]);
            }
        }
    }
}