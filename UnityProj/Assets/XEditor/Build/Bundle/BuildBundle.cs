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
            System.Diagnostics.Stopwatch stopwatch = new();
            stopwatch.Start();
            var channelCfg = GameEditorConfig.Instance.GetChannelByName(bundleParam.channel);
            var path = EditorUtil.AssetParentPath + EditorConst.BundleDirectory + bundleParam.channel;
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            OnBuildBefore(bundleParam);
            var tasks = CreateBuildTask();
            var builds = CreateAssetBundleBuild(bundleParam.bundleConfig);
            var buildTarget = channelCfg.buildTarget;
            var parameters = new BundleBuildParameters(buildTarget, BuildPipeline.GetBuildTargetGroup(buildTarget), path) {
                UseCache = true,
                BundleCompression = bundleParam.buildCompression,
                ContentBuildFlags = ContentBuildFlags.None,
                AppendHash = false
            };
            var content = new BundleBuildContent(builds);
            IRawAssetsList rawAssetsList = new RawAssetsList();
            IBundleBuildResults results;
            ReturnCode exitCode = ContentPipeline.BuildAssetBundles(parameters, content, out results, tasks, bundleParam, rawAssetsList);
            stopwatch.Stop();
            Debug.Log($"build complete status:{exitCode.ToString()},time:{stopwatch.ElapsedMilliseconds / 1000}s");
            return exitCode >= ReturnCode.Success;
        }


        private static bool BuildCheck(BuildBundleParam bundleParam) {
            var ins = BundleConfig.Instance;
            if (ins == null || ins.items == null || ins.items.Count == 0) {
                XLog.Error("bundleConfig is null");
                return false;
            }
            if (bundleParam == null) {
                XLog.Error("bundleParam is null");
                return false;
            }
            var channelCfg = GameEditorConfig.Instance.GetChannelByName(bundleParam.channel);
            if (channelCfg == null) {
                XLog.Error("not find channel:" + bundleParam.channel);
                return false;
            }
            if (bundleParam.bundleConfig == null) {
                XLog.Error("bundleConfig is null");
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
            list.Add(new CopyRawAssetTask());   //拷贝原生文件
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



        public static List<AssetBundleBuild> CreateAssetBundleBuild(BundleConfig config) {
            if (config == null || config.items == null || config.items.Count < 1) return null;
            List<AssetBundleBuild> builds = new List<AssetBundleBuild>(256);
            foreach (var cfg in config.items) {
                if (!cfg.isRawAssets) {
                    switch (cfg.packType) {
                        case PackType.Single:
                            var items = PackSignle(cfg.path, cfg.searchType);
                            if (items != null) builds.AddRange(items);
                            break;
                        case PackType.Folder:
                            var item = PackFolder(cfg.path, cfg.searchType);
                            if (!string.IsNullOrEmpty(item.assetBundleName)) builds.Add(item);
                            break;
                        case PackType.FolderRecursively:
                            items = PackFolderRecursively(cfg.path, cfg.searchType);
                            if (items != null) builds.AddRange(items);
                            break;
                    }
                }
            }
            return builds;

        }

        private static List<AssetBundleBuild> PackSignle(string path, string searchType) {
            string[] exts = searchType.Split(',');
            var files = XFrame.FileUtil.GetFilesByExts(path, exts);
            if (files == null || files.Count() < 1) return null;
            List<AssetBundleBuild> builds = new(files.Count());
            foreach (var file in files) {
                var asset = XFrame.FileUtil.SysPathToUnityPath(file);
                AssetBundleBuild build = new() {
                    assetNames = new string[] { asset },
                    assetBundleName = GetBundleName(asset, GameEditorConfig.Instance.isBundleHashName)
                };
                build.addressableNames = GetAddressableNames(build.assetNames);
                builds.Add(build);
            }
            return builds;
        }

        private static AssetBundleBuild PackFolder(string path, string searchType) {
            string[] exts = searchType.Split(',');
            var files = XFrame.FileUtil.GetFilesByExts(path, exts);
            if (files == null || files.Count() < 1) return default;
            AssetBundleBuild build = new() {
                assetNames = files.Select(t => XFrame.FileUtil.SysPathToUnityPath(t)).ToArray(),
                assetBundleName = GetBundleName(path, GameEditorConfig.Instance.isBundleHashName)
            };
            build.addressableNames = GetAddressableNames(build.assetNames);
            return build;
        }

        private static AssetBundleBuild PackFolder(string path, string[] exts, SearchOption searchOption) {
            var files = XFrame.FileUtil.GetFilesByExts(path, exts, searchOption);
            if (files == null || files.Count() < 1) return default;
            AssetBundleBuild build = new() {
                assetNames = files.Select(t => XFrame.FileUtil.SysPathToUnityPath(t)).ToArray(),
                assetBundleName = GetBundleName(path, GameEditorConfig.Instance.isBundleHashName)
            };
            build.addressableNames = GetAddressableNames(build.assetNames);
            return build;
        }

        private static List<AssetBundleBuild> PackFolderRecursively(string path, string searchType) {
            string[] exts = searchType.Split(',');
            DirectoryInfo info = new DirectoryInfo(path);
            var directoryInfos = info.GetDirectories("*", SearchOption.AllDirectories);
            List<AssetBundleBuild> builds = new List<AssetBundleBuild>();
            var build = PackFolder(path, exts, SearchOption.TopDirectoryOnly);
            if (!string.IsNullOrEmpty(build.assetBundleName)) builds.Add(build);
            foreach (var directory in directoryInfos) {
                build = PackFolder(directory.FullName, exts, SearchOption.TopDirectoryOnly);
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
                    temp = temp[..temp.LastIndexOf(".", StringComparison.Ordinal)];
                }
                addrNames[i] = temp;
            }
            return addrNames;
        }


        public static string GetBundleName(string path, bool isUseHash) {
            string name = XFrame.FileUtil.SysPathToUnityPath(path);
            name = name.StartsWith(GameConfig.Instance.resRootPath) ? name = name[GameConfig.Instance.resRootPath.Length..] : name;
            if (name.Contains('.')) {
                name = (name[..name.LastIndexOf(".", StringComparison.Ordinal)] + AppConst.BundleExt).ToLower();
            } else {
                name = (name + "/" + Path.GetFileNameWithoutExtension(name) + AppConst.BundleExt).ToLower();
            }
            if (isUseHash) name = HashUtil.Md5(name);
            return name;

        }



    }
}