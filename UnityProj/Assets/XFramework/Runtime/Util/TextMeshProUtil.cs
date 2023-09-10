using System.Reflection;
using TMPro;


namespace XFramework {
    public class TextMeshProUtil {
        public static void SetTmpSettings(TMP_Settings settings) {
            var settingsType = settings.GetType();
            var settingsInstanceInfo = settingsType.GetField("s_Instance",BindingFlags.Static | BindingFlags.NonPublic);
            settingsInstanceInfo.SetValue(null,settings);
        }


#if UNITY_EDITOR
        [UnityEditor.Callbacks.DidReloadScripts]
        public static void LoadSetting() {
            var setting = UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/Res/Font/TMP Settings.asset");
            SetTmpSettings(setting);

        }
#endif
    }
}
