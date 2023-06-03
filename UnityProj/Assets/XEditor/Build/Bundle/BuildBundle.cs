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
using XFrame;
using BuildCompression = UnityEngine.BuildCompression;
using FileUtil = UnityEditor.FileUtil;
using UnityEditor.Build.Pipeline.Utilities;
using UnityEditorInternal;

namespace XEditor {




    public class BuildBundle {

        public static bool Build(BuildBundleParam bundleParam) {

            System.Diagnostics.Stopwatch stopwatch = new();
            stopwatch.Start();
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
                new GenerateUpdate(),   //Custom 移动本次更新的文件
                new GenerateManifest(), //Custom 生成bundle manifest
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
                new GenerateUpdate(),   //Custom 移动本次更新的文件
                new GenerateManifest(), //Custom 生成bundle manifest
                new GenerateVersionData(), //Custom 生成版本文件
                new CopyUpdateToTemp(), //Custom 拷贝更新文件到临时目录
            };
            return list;
        }



        public static List<AssetBundleBuild> CreateAssetBundleBuild(List<BundleConfigItem> configs) {
            if (configs == null || configs.Count < 1) return null;
            List<AssetBundleBuild> builds = new(256);
            foreach (var cfg in configs) {
                if (!cfg.isRaw) {
                    switch (cfg.packType) {
                        case PackType.Single:
                            var items = PackSignle(cfg.path,cfg.searchType);
                            if (items != null) builds.AddRange(items);
                            break;
                        case PackType.Folder:
                            var item = PackFolder(cfg.path,cfg.searchType);
                            if (!string.IsNullOrEmpty(item.assetBundleName)) builds.Add(item);
                            break;
                        case PackType.FolderRecursively:
                            items = PackFolderRecursively(cfg.path,cfg.searchType);
                            if (items != null) builds.AddRange(items);
                            break;
                    }
                }
            }
            return builds;

        }




        private static List<AssetBundleBuild> PackSignle(string path,string searchType) {
            string[] exts = searchType.Split(',');
            var files = XFrame.FileUtil.GetFilesByExts(path,exts);
            if (files == null || files.Count() < 1) return null;
            List<AssetBundleBuild> builds = new(files.Count());
            foreach (var file in files) {
                var asset = XFrame.FileUtil.SysPathToUnityPath(file);
                AssetBundleBuild build = new() {
                    assetNames = new string[] { asset },
                    assetBundleName = GetBundleName(asset,GameEditorConfig.Instance.isBundleHashName)
                };
                build.addressableNames = GetAddressableNames(build.assetNames);
                builds.Add(build);
            }
            return builds;
        }

        private static AssetBundleBuild PackFolder(string path,string searchType) {
            string[] exts = searchType.Split(',');
            var files = XFrame.FileUtil.GetFilesByExts(path,exts);
            if (files == null || files.Count() < 1) return default;
            AssetBundleBuild build = new() {
                assetNames = files.Select(t => XFrame.FileUtil.SysPathToUnityPath(t)).ToArray(),
                assetBundleName = GetBundleName(path,GameEditorConfig.Instance.isBundleHashName)
            };
            build.addressableNames = GetAddressableNames(build.assetNames);
            return build;
        }

        private static AssetBundleBuild PackFolder(string path,string[] exts,SearchOption searchOption) {
            var files = XFrame.FileUtil.GetFilesByExts(path,exts,searchOption);
            if (files == null || files.Count() < 1) return default;
            AssetBundleBuild build = new() {
                assetNames = files.Select(t => XFrame.FileUtil.SysPathToUnityPath(t)).ToArray(),
                assetBundleName = GetBundleName(path,GameEditorConfig.Instance.isBundleHashName)
            };
            build.addressableNames = GetAddressableNames(build.assetNames);
            return build;
        }

        private static List<AssetBundleBuild> PackFolderRecursively(string path,string searchType) {
            string[] exts = searchType.Split(',');
            DirectoryInfo info = new DirectoryInfo(path);
            var directoryInfos = info.GetDirectories("*",SearchOption.AllDirectories);
            List<AssetBundleBuild> builds = new List<AssetBundleBuild>();
            var build = PackFolder(path,exts,SearchOption.TopDirectoryOnly);
            if (!string.IsNullOrEmpty(build.assetBundleName)) builds.Add(build);
            foreach (var directory in directoryInfos) {
                build = PackFolder(directory.FullName,exts,SearchOption.TopDirectoryOnly);
                if (!string.IsNullOrEmpty(build.assetBundleName)) builds.Add(build);

            }
            return builds;


        }


        private static string[] GetAddressableNames(string[] names) {
            var addrNames = new string[names.Length];
            for (int i = 0; i < names.Length; i++) {
                var item = names[i];
                var temp = item;
                if (item.StartsWith(GameConfig.Instance.resRootPath)) {
                    temp = item[GameConfig.Instance.resRootPath.Length..];
                    temp = temp[..temp.LastIndexOf(".",StringComparison.Ordinal)];
                }
                addrNames[i] = temp;
            }
            return addrNames;
        }


        public static string GetBundleName(string path,bool isUseHash) {
            string name = XFrame.FileUtil.SysPathToUnityPath(path);
            name = name.StartsWith(GameConfig.Instance.resRootPath) ? name = name[GameConfig.Instance.resRootPath.Length..] : name;
            if (name.Contains('.')) {
                name = (name[..name.LastIndexOf(".",StringComparison.Ordinal)] + AppConst.BundleExt).ToLower();
            } else {
                name = (name + "/" + Path.GetFileNameWithoutExtension(name) + AppConst.BundleExt).ToLower();
            }
            if (isUseHash) name = HashUtil.Md5(name);
            return name;

        }



    }
}