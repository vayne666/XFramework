using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace XEditor {
    public class BuildApp {

        
        public bool isCheck;

        public static void TestBuild() {
            BuildAppParam buildAppParam = new BuildAppParam();
            buildAppParam.target = BuildTarget.Android;
            buildAppParam.targetGroup = BuildTargetGroup.Android;
            buildAppParam.scenes = new string[] { "Assets/Scenes/Init.unity", };
            buildAppParam.appName = "qaq.apk";
            Build(buildAppParam);
        }

        public static void Build(BuildAppParam buildParam) {
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions {
                target = buildParam.target,
                targetGroup = buildParam.targetGroup,
                scenes = buildParam.scenes,
                locationPathName = buildParam.appName
            };
            BuildPipeline.BuildPlayer(buildPlayerOptions);
        }
    }
}