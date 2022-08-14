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

namespace XEditor {
    public class BuildBundle {

        //TODO 多个后缀的文件搜索

        public static bool Build(BuildBundleParam bundleParam) {
            if (!BuildCheck(bundleParam)) {
                return false;
            }
            var channelCfg = GameEditorConfig.Instance.GetChannelByName(bundleParam.channel);
            var path = EditorUtil.AssetParentPath + EditorConst.BundleDirectory + bundleParam.channel;
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            OnBuildBefore(bundleParam);
            var tasks = CreateBuildTask();
            List<string> rawAssets = new List<string>(20);
            var builds = CreateBundleBuildByConfig(rawAssets);
            var buildTarget = channelCfg.buildTarget;
            var parameters = new BundleBuildParameters(buildTarget, BuildPipeline.GetBuildTargetGroup(buildTarget), path) {
                UseCache = true,
                BundleCompression = bundleParam.buildCompression,
                ContentBuildFlags = ContentBuildFlags.None,
                AppendHash = false
            };
            var content = new BundleBuildContent(builds);
            IBundleBuildResults results;
            ReturnCode exitCode = ContentPipeline.BuildAssetBundles(parameters, content, out results, tasks, bundleParam);
            Debug.Log("build complete:" + exitCode.ToString());
            return exitCode >= ReturnCode.Success;
        }





        private static bool BuildCheck(BuildBundleParam bundleParam) {
            var ins = BundleConfig.Instance;
            if (ins == null || ins.items == null || ins.items.Count == 0) {
                XLog.LogError("bundleConfig is null");
                return false;
            }
            if (bundleParam == null) {
                XLog.LogError("bundleParam is null");
                return false;
            }
            var channelCfg = GameEditorConfig.Instance.GetChannelByName(bundleParam.channel);
            if (channelCfg == null) {
                XLog.LogError("not find channel:" + bundleParam.channel);
                return false;
            }
            if (bundleParam.bundleConfig == null) {
                XLog.LogError("bundleConfig is null");
                return false;
            }
            return true;
        }


        private static void OnBuildBefore(BuildBundleParam bundleParam) {
            var path = EditorUtil.AssetParentPath + "Bundle/" + bundleParam.channel;
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }







        public static void BuildBundle1(string path) {

        }


        private static IList<IBuildTask> CreateBuildTask() {
            List<IBuildTask> list = new List<IBuildTask>();
            list.Add(new SwitchToBuildPlatform()); //切换平台
            list.Add(new RebuildSpriteAtlasCache()); //rebuild图集
            list.Add(new BuildPlayerScripts()); //build脚本
            list.Add(new PostScriptsCallback());
            list.Add(new CalculateSceneDependencyData()); //计算场景依赖
            list.Add(new CalculateCustomDependencyData()); //计算自定义资源依赖
            list.Add(new CalculateAssetDependencyData()); //计算资源依赖
            list.Add(new StripUnusedSpriteSources()); //剔除图集散图
            list.Add(new PostDependencyCallback());
            list.Add(new CheckDependency());
            list.Add(new GenerateBundlePacking()); //分配Bundle  --todo
            list.Add(new GenerateBundleCommands());
            list.Add(new GenerateSubAssetPathMaps());
            list.Add(new GenerateBundleMaps());
            list.Add(new PostPackingCallback());
            list.Add(new WriteSerializedFiles());
            list.Add(new ArchiveAndCompressBundles());
            list.Add(new AppendBundleHash());
            list.Add(new GenerateLinkXml());
            list.Add(new PostWritingCallback());
            list.Add(new CreateManifestTask()); //生成bundle manifest
            //list.Add(new CreateBundleInfoTask()); //对比上次结果 拷贝新增文件到临时目录
            list.Add(new CreateVersionTask()); //对比上次结果 拷贝新增文件到临时目录
            //todo call complete callback(changefiles)
            return list;
        }

        private static IList<IBuildTask> CreateBuildTask(bool shaderTask, bool monoScriptTask) {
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


        private static List<AssetBundleBuild> CreateBundleBuildByConfig(List<string> rawAssets) {
            var config = BundleConfig.Instance;
            var builds = new List<AssetBundleBuild>();
            if (config.items == null) return builds;
            foreach (var item in config.items) {
                if (!item.path.StartsWith(GameConfig.Instance.resRootPath)) continue;
                switch (item.packType) {
                    case PackType.Single:
                        if (item.isRawAssets)
                            GetRawAssets(item, rawAssets);
                        else
                            GetBuildBySingle(item, builds);
                        break;
                    case PackType.Folder:
                        GetBuildByFolder(item, builds);
                        break;
                    case PackType.FolderRecursively:
                        GetBuildByFolderRecursively(item, builds);
                        break;
                }
            }

            return builds;
        }


        #region GetAssets

        private static void GetBuildBySingle(BundleConfigItem item, List<AssetBundleBuild> builds) {
            var files = XFrame.FileUtil.GetFilesByPath(item.path, item.searchType, SearchOption.AllDirectories);
            builds.AddRange(files.Select(path => new AssetBundleBuild {
                assetNames = new string[] { path },
                assetBundleName = GetBundleNameByFile(path, item.packType)
            }));
        }


        private static void GetBuildByFolder(BundleConfigItem item, List<AssetBundleBuild> builds) {
            var files = XFrame.FileUtil.GetFilesByPath(item.path, item.searchType, SearchOption.AllDirectories);
            var build = new AssetBundleBuild { assetNames = new string[files.Length] };
            for (var i = 0; i < files.Length; i++) {
                //var logicPath = FileUtil.GetLogicalPath(files[i]);
                build.assetNames[i] = files[i];
            }

            build.assetBundleName = GetBundleNameByFolder(item.path);
            builds.Add(build);
        }

        private static void GetBuildByFolderRecursively(BundleConfigItem item, List<AssetBundleBuild> builds) {
            var files = XFrame.FileUtil.GetFilesAndChildByPath(item.path, item.searchType);
            foreach (var file in files) {
                var build = new AssetBundleBuild { assetNames = new string[files.Values.Count] };
                var path = EditorUtil.SystemPath2UnityPath(file.Key);
                build.assetBundleName = GetBundleNameByFolder(path);
                for (int i = 0; i < files.Values.Count; i++) {
                    build.assetNames[i] = EditorUtil.SystemPath2UnityPath(file.Value[i].FullName);
                }

                builds.Add(build);
            }
        }


        private static string GetBundleNameByFile(string assetName, PackType packType) {
            var name = assetName[GameConfig.Instance.resRootPath.Length..];
            name = (name[..name.LastIndexOf(".", StringComparison.Ordinal)] + AppConst.BundleExt).ToLower();
            if (GameEditorConfig.Instance.isBundleHashName) name = HashUtil.Md5(name);
            return name;
        }

        private static string GetBundleNameByFolder(string path) {
            var name = path[GameConfig.Instance.resRootPath.Length..];
            name = (name + "/" + Path.GetFileNameWithoutExtension(name) + AppConst.BundleExt).ToLower();
            if (GameEditorConfig.Instance.isBundleHashName) name = HashUtil.Md5(name);
            return name;
        }

        private static void GetRawAssets(BundleConfigItem item, List<string> rawAssets) {
            var files = XFrame.FileUtil.GetFilesByPath(item.path, item.searchType, SearchOption.AllDirectories);
            foreach (var file in files) {
                var path = FileUtil.GetLogicalPath(file).Substring(GameConfig.Instance.resRootPath.Length);
                rawAssets.Add(path);
            }
        }

        #endregion





    }
}