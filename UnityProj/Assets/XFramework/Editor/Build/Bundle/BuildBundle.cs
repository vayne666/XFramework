using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Content;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEditor.Build.Pipeline.Tasks;
using XFramework;
using BuildCompression = UnityEngine.BuildCompression;
using FileUtil = UnityEditor.FileUtil;
using UnityEditor.Build.Pipeline.Utilities;
using UnityEditorInternal;

namespace XFramework.Editor {

    public class BuildBundle {

        public static bool Build(BuildBundleParam bundleParam) {

            System.Diagnostics.Stopwatch stopwatch = new();
            stopwatch.Start();
            if (bundleParam.forceReBuild) {
                XFramework.XFileUtil.DeleteDirectoryAllFile(bundleParam.path);
            }
            var parameters = CreateBuildBundleParam(bundleParam);
            IList<IBuildTask> tasks = null;
            switch (bundleParam.buildType) {
                case BuildType.Standard:
                    tasks = CreateBuildTask();
                    break;
                case BuildType.Bundle:
                    tasks = CreateBuildTaskByBundleOnly();
                    break;
                case BuildType.Version:
                    tasks = CreateBuildTaskByVersionOnly();
                    break;
            }
            var content = new BundleBuildContent(bundleParam.bundleLayout.builds);
            IAssetInfos assetInfos = new AssetInfos();
            ReturnCode exitCode = ContentPipeline.BuildAssetBundles(parameters,content,out IBundleBuildResults results,tasks,bundleParam,assetInfos);

            stopwatch.Stop();
            Debug.Log($"build complete status:{exitCode},time:{stopwatch.ElapsedMilliseconds / 1000}s");
            return exitCode >= ReturnCode.Success;
        }


        private static BundleBuildParameters CreateBuildBundleParam(BuildBundleParam bundleParam) {
            BuildTarget buildTarget = bundleParam.target;
            var parameters = new BundleBuildParameters(buildTarget,BuildPipeline.GetBuildTargetGroup(buildTarget),bundleParam.path) {
                UseCache = bundleParam.isUseCache,
                BundleCompression = bundleParam.compression,
                ContentBuildFlags = ContentBuildFlags.None,
                AppendHash = bundleParam.isAppendHash,
            };
            return parameters;
        }

        private static IList<IBuildTask> CreateBuildTask() {
            List<IBuildTask> list = new() {
                //list.Add(new SwitchToBuildPlatform()); //切换平台
                new RebuildSpriteAtlasCache(), //rebuild图集
                new BuildPlayerScripts(), //build脚本
                new PostScriptsCallback(),
                new CalculateSceneDependencyData(), //计算场景依赖
                new CalculateCustomDependencyData(), //计算自定义资源依赖
                new CalculateAssetDependencyData(), //计算资源依赖
                new StripUnusedSpriteSources(), //剔除图集散图
                new PostDependencyCallback(),
                new CheckDependency(),  //Custom
                new GenerateBundlePacking(), //分配Bundle  --todo
                new GenerateBundleCommands(),
                new GenerateSubAssetPathMaps(),
                new GenerateBundleMaps(),
                new PostPackingCallback(),
                new WriteSerializedFiles(),
                new ArchiveAndCompressBundles(),
                new AppendBundleHash(),
                new GenerateLinkXml(),
                new PostWritingCallback(),
                new CopyRawAsset(),   //Custom 拷贝原生文件
                new GenerateAssetInfo(),   //Custom 生成所有文件的信息 name hash size
                new GenerateManifest(), //Custom 生成bundle manifest
                new GenerateUpdate(),   //Custom 移动本次更新的文件
                new GenerateVersionData(), //Custom 生成版本文件
                new CopyUpdateToTemp(), //Custom 拷贝更新文件到临时目录
            };
            //todo call complete callback(changefiles)
            return list;
        }

        private static IList<IBuildTask> CreateBuildTask(bool shaderTask,bool monoScriptTask) {
            List<IBuildTask> list = new List<IBuildTask>();
            list.Add(new SwitchToBuildPlatform());
            list.Add(new RebuildSpriteAtlasCache());
            list.Add(new BuildPlayerScripts());
            list.Add(new PostScriptsCallback());
            list.Add(new CalculateSceneDependencyData());
            list.Add(new CalculateCustomDependencyData());
            list.Add(new CalculateAssetDependencyData());
            list.Add(new StripUnusedSpriteSources());
            if (shaderTask) {
                list.Add(new CreateBuiltInShadersBundle("UnityBuiltInShaders.bundle"));
            }

            if (monoScriptTask) {
                list.Add(new CreateMonoScriptBundle("UnityMonoScripts.bundle"));
            }

            list.Add(new PostDependencyCallback());
            list.Add(new GenerateBundlePacking());
            if (shaderTask || monoScriptTask) {
                list.Add(new UpdateBundleObjectLayout());
            }

            list.Add(new GenerateBundleCommands());
            list.Add(new GenerateSubAssetPathMaps());
            list.Add(new GenerateBundleMaps());
            list.Add(new PostPackingCallback());
            list.Add(new WriteSerializedFiles());
            list.Add(new ArchiveAndCompressBundles());
            list.Add(new AppendBundleHash());
            list.Add(new GenerateLinkXml());
            list.Add(new PostWritingCallback());
            return list;
        }

        private static IList<IBuildTask> CreateBuildTaskByBundleOnly() {
            List<IBuildTask> list = new() {
                //list.Add(new SwitchToBuildPlatform()); //切换平台
                new RebuildSpriteAtlasCache(), //rebuild图集
                new BuildPlayerScripts(), //build脚本
                new PostScriptsCallback(),
                new CalculateSceneDependencyData(), //计算场景依赖
                new CalculateCustomDependencyData(), //计算自定义资源依赖
                new CalculateAssetDependencyData(), //计算资源依赖
                new StripUnusedSpriteSources(), //剔除图集散图
                new PostDependencyCallback(),
                new CheckDependency(),  //Custom
                new GenerateBundlePacking(), //分配Bundle  --todo
                new GenerateBundleCommands(),
                new GenerateSubAssetPathMaps(),
                new GenerateBundleMaps(),
                new PostPackingCallback(),
                new WriteSerializedFiles(),
                new ArchiveAndCompressBundles(),
                new AppendBundleHash(),
                new GenerateLinkXml(),
                new PostWritingCallback(),
                new CopyRawAsset(),   //Custom 拷贝原生文件
            };
            return list;
        }

        private static IList<IBuildTask> CreateBuildTaskByVersionOnly() {
            List<IBuildTask> list = new List<IBuildTask>() {
                new GenerateAssetInfo(),   //Custom 生成所有文件的信息 name hash size
                new GenerateManifest(), //Custom 生成bundle manifest
                new GenerateUpdate(),   //Custom 移动本次更新的文件
                new GenerateVersionData(), //Custom 生成版本文件
                new CopyUpdateToTemp(), //Custom 拷贝更新文件到临时目录
            };
            return list;
        }



    }
}