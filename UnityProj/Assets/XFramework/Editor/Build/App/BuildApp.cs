using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using XFramework;

namespace XFramework.Editor {
    public class BuildApp {


        public bool isCheck;

        public static void TestBuild() {
            BuildAppParam buildAppParam = new BuildAppParam();
            buildAppParam.target = BuildTarget.Android;
            buildAppParam.targetGroup = BuildTargetGroup.Android;
            buildAppParam.scenes = new string[] { "Assets/Scenes/Init.unity",};
            buildAppParam.appName = "qaq.apk";
            Build(buildAppParam);
        }

        public static void Build(BuildAppParam buildParam) {
            OnBuildBefore(buildParam);
            var appName = GetAppName(buildParam);
            var path = BuildTools.GetBuildPath(buildParam.channelName);
            XFramework.XFileUtil.CreateDirectory(path);
            appName = path + appName;
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions {
                target = buildParam.target,
                targetGroup = buildParam.targetGroup,
                scenes = buildParam.scenes,
                locationPathName = appName,
            };
            BuildOptions options = BuildOptions.None;
            if (buildParam.isDeepProfilr) options |= BuildOptions.Development;
            if (buildParam.isProfiler) options |= BuildOptions.ConnectWithProfiler;
            if (buildParam.isDeepProfilr) options |= BuildOptions.EnableDeepProfilingSupport;
            buildPlayerOptions.options = options;
            Debug.Log(buildPlayerOptions.locationPathName);
            BuildPipeline.BuildPlayer(buildPlayerOptions);
        }


        private static void OnBuildBefore(BuildAppParam buildAppParam) {

            EditorUserBuildSettings.development = buildAppParam.isDev;
            EditorUserBuildSettings.connectProfiler = buildAppParam.isProfiler;
            EditorUserBuildSettings.buildWithDeepProfilingSupport = buildAppParam.isDeepProfilr;

            PlayerSettings.productName = buildAppParam.appDisplayName;
            string appid = buildAppParam.isDebug ? buildAppParam.appIdentifier + ".debug" : buildAppParam.appIdentifier;
            PlayerSettings.SetApplicationIdentifier(buildAppParam.targetGroup,appid);
            SetAppIcon(buildAppParam.iconPath,buildAppParam.target);
            SetSplash(buildAppParam.splashPath);
            PlayerSettings.bundleVersion = buildAppParam.ShowVersion;
#if UNITY_ANDROID
            Debug.LogError("OnBuildBefore");
            PlayerSettings.Android.bundleVersionCode = buildAppParam.AppVersion;
            PlayerSettings.Android.keystoreName = BuildTools.GetKeystorePath(buildAppParam.channelName);
            PlayerSettings.Android.keystorePass = BuildTools.GetKeystorePwd(buildAppParam.channelName);
            string alias = "";
            string pwd = "";
            BuildTools.GetkeyaliasPass(buildAppParam.channelName,out alias,out pwd);
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = pwd;
#elif UNITY_IOS
            PlayerSettings.iOS.buildNumber = buildAppParam.appVersion.ToString();
#endif

            //
            //XFrame.FileUtil.Save(EditorConst.ResourcePath + AppConst.BuildTime,buildAppParam.buildTime);
            GameConfig.Ins.buildTime = buildAppParam.buildTime;
            GameConfig.Ins.isEditorAsset = false;
            GameConfig.Ins.isAllAsset = buildAppParam.isAllAsset;
            AssetDatabase.SaveAssets();
            XFramework.XFileUtil.Save(EditorConst.ResourcePath + AppConst.VersionName,buildAppParam.versiondata.ToString());

            AssetDatabase.Refresh();
            //set appId            
            //set icon
            //set splash
            //set version
            //set key store

        }


        public static void SetAppIcon(string path,BuildTarget buildTarget) {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var nameBuild = GetNameBuild(buildTarget);
            Texture2D[] texs = null;
            if (icon != null) {
                var size = PlayerSettings.GetIconSizes(nameBuild,IconKind.Any);
                texs = new Texture2D[size.Length];
                for (int i = 0; i < size.Length; i++) {
                    texs[i] = icon;
                }
            }
            if (texs != null) {
                PlayerSettings.SetIcons(nameBuild,texs,IconKind.Any);
            }
        }

        public static void SetSplash(string path) {
            var tex = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            if (tex != null) {
                Debug.Log($"BuildApp SetSplash:{path}");
                var logo = new PlayerSettings.SplashScreenLogo();
                logo.duration = 2;
                logo.logo = tex;
                PlayerSettings.SplashScreen.logos = new PlayerSettings.SplashScreenLogo[1] { logo };
            }
        }


        private static NamedBuildTarget GetNameBuild(BuildTarget buildTarget) {
            var namedBuild = buildTarget switch {
                BuildTarget.Android => NamedBuildTarget.Android,
                BuildTarget.iOS => NamedBuildTarget.iOS,
                BuildTarget.StandaloneWindows or BuildTarget.StandaloneWindows64 => NamedBuildTarget.Standalone,
                BuildTarget.WebGL => NamedBuildTarget.WebGL,
                _ => NamedBuildTarget.Unknown,
            };
            return namedBuild;
        }

        private static string GetAppName(BuildAppParam appParam) {
            // ≤‚ ‘”¶”√_1.0.0_230217_194738437_debug.apk
            string time = DateTime.Now.ToString("yyMMdd");
            string flg = appParam.isDebug ? "debug" : "release";
            string appName = $"{appParam.appName}_{appParam.ShowVersion}_{time}_{appParam.buildTime}_{flg}";
            switch (appParam.target) {
                case BuildTarget.StandaloneWindows:
                    appName += ".exe";
                    break;
                case BuildTarget.StandaloneWindows64:
                    appName += ".exe";
                    break;
                case BuildTarget.Android:
                    appName += ".apk";
                    break;
                default:
                    break;
            }
            return appName;
        }
    }
}