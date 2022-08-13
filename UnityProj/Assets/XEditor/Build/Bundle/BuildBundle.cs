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
        private const string AssetRoot = "Assets/Res";
        private const string BundleExt = ".Bunle";


        [MenuItem(EditorConst.EdortMenuRoot + "TestBuild")]
        public static void TestBuild() {


            var path = EditorUtil.AssetParentPath + "Bundle";
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            Debug.Log("build path:" + path);
            var tasks = CreateBuildTask();
            List<string> rawAssets = new List<string>(20);
            var builds = CreateBundleBuildByConfig(rawAssets);

            var targetPlatform = BuildTarget.StandaloneWindows64;
            var group = BuildPipeline.GetBuildTargetGroup(targetPlatform);
            var parameters = new BundleBuildParameters(targetPlatform, group, path);
            var content = new BundleBuildContent(builds);
            parameters.UseCache = true;
            parameters.BundleCompression = BuildCompression.LZ4;
            parameters.ContentBuildFlags = ContentBuildFlags.None;

            IBundleBuildResults results;
            ReturnCode exitCode = ContentPipeline.BuildAssetBundles(parameters, content, out results, tasks);
            Debug.Log("build complete:" + exitCode.ToString());
            //HashUnsafeUtilities.ComputeHash128
            //HashUtilities.ComputeHash128()
        }



        [MenuItem(EditorConst.EdortMenuRoot + "test hash")]
        public static void Test11() {

        }


        public static bool Build(BuildBundleParam bundleParam) {
            if (!BuildCheck(bundleParam)) {
                return false;
            }
            var channelCfg = GameEditorConfig.Instance.GetChannelByName(bundleParam.channel);
            var path = EditorUtil.AssetParentPath + "Bundle/" + bundleParam.channel;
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
            //CompatibilityBuildPipeline.BuildAssetBundles(path, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64);
            //ContentPipeline.BuildAssetBundles()
            //??��??????????????MDS????????????��????????????copy??updateTemp??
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
            var name = assetName.Substring(GameConfig.Instance.resRootPath.Length);
            name = name.Substring(0, name.LastIndexOf(".", StringComparison.Ordinal));
            return (name + AppConst.BundleExt).ToLower();
        }

        private static string GetBundleNameByFolder(string path) {
            path = path.Substring(GameConfig.Instance.resRootPath.Length);
            return (path + "/" + Path.GetFileNameWithoutExtension(path) + AppConst.BundleExt).ToLower();
        }

        private static void GetRawAssets(BundleConfigItem item, List<string> rawAssets) {
            var files = XFrame.FileUtil.GetFilesByPath(item.path, item.searchType, SearchOption.AllDirectories);
            foreach (var file in files) {
                var path = FileUtil.GetLogicalPath(file).Substring(GameConfig.Instance.resRootPath.Length);
                rawAssets.Add(path);
            }
        }

        #endregion


        private static void CreateManifest(IBuildResults results) {

        }

        private static void CreateBundleInfo() {

        }






        //public static ReturnCode BuildAssetBundles(IBundleBuildParameters parameters, IBundleBuildContent content, out IBundleBuildResults result, IList<IBuildTask> taskList, params IContextObject[] contextObjects) {
        //    if (BuildPipeline.isBuildingPlayer) {
        //        result = null;
        //        BuildLogger.LogException(new InvalidOperationException("Cannot build asset bundles while a build is in progress"));
        //        return ReturnCode.Exception;
        //    }

        //    if (parameters == null) {
        //        result = null;
        //        BuildLogger.LogException(new ArgumentNullException("parameters"));
        //        return ReturnCode.Exception;
        //    }

        //    if (taskList.IsNullOrEmpty()) {
        //        result = null;
        //        BuildLogger.LogException(new ArgumentException("Argument cannot be null or empty.", "taskList"));
        //        return ReturnCode.Exception;
        //    }

        //    if (ValidationMethods.HasDirtyScenes()) {
        //        result = null;
        //        return ReturnCode.UnsavedChanges;
        //    }

        //    ThreadingManager.WaitForOutstandingTasks();
        //    BuildContext buildContext = new BuildContext(contextObjects);
        //    BuildLog buildLog = null;
        //    if (!buildContext.TryGetContextObject(out IBuildLogger contextObject)) {
        //        contextObject = (buildLog = new BuildLog());
        //        buildContext.SetContextObject(buildLog);
        //    }

        //    using (contextObject.ScopedStep(LogLevel.Info, "AssetDatabase.SaveAssets")) {
        //        AssetDatabase.SaveAssets();
        //    }

        //    result = new BundleBuildResults();
        //    ReturnCode returnCode;
        //    using (new SceneStateCleanup()) {
        //        using (ProgressTracker contextObject3 = new ProgressTracker()) {
        //            using (new AutoBuildCacheUtility()) {
        //                using (BuildInterfacesWrapper contextObject2 = new BuildInterfacesWrapper()) {
        //                    using (BuildCache buildCache = new BuildCache(parameters.CacheServerHost, parameters.CacheServerPort)) {
        //                        Directory.CreateDirectory(parameters.TempOutputFolder);
        //                        Directory.CreateDirectory(parameters.ScriptOutputFolder);
        //                        try {
        //                            buildContext.SetContextObject(parameters);
        //                            buildContext.SetContextObject(content);
        //                            buildContext.SetContextObject(result);
        //                            buildContext.SetContextObject(contextObject2);
        //                            buildContext.SetContextObject(contextObject3);
        //                            buildContext.SetContextObject(buildCache);
        //                            if (!buildContext.ContainsContextObject(typeof(IDeterministicIdentifiers))) {
        //                                IDeterministicIdentifiers contextObject4;
        //                                if (!parameters.ContiguousBundles) {
        //                                    IDeterministicIdentifiers deterministicIdentifiers = new Unity5PackedIdentifiers();
        //                                    contextObject4 = deterministicIdentifiers;
        //                                } else {
        //                                    IDeterministicIdentifiers deterministicIdentifiers = new PrefabPackedIdentifiers();
        //                                    contextObject4 = deterministicIdentifiers;
        //                                }

        //                                buildContext.SetContextObject(contextObject4);
        //                            }

        //                            buildContext.SetContextObject(new BuildDependencyData());
        //                            buildContext.SetContextObject(new BundleWriteData());
        //                            buildContext.SetContextObject(BuildCallbacks);
        //                            buildCache.SetBuildLogger(contextObject);
        //                        } catch (Exception e) {
        //                            result = null;
        //                            BuildLogger.LogException(e);
        //                            return ReturnCode.Exception;
        //                        }

        //                        returnCode = BuildTasksRunner.Validate(taskList, buildContext);
        //                        if (returnCode >= ReturnCode.Success) {
        //                            returnCode = BuildTasksRunner.Run(taskList, buildContext);
        //                        }

        //                        if (Directory.Exists(parameters.TempOutputFolder)) {
        //                            Directory.Delete(parameters.TempOutputFolder, recursive: true);
        //                        }

        //                        if (buildLog != null) {
        //                            string outputFilePathForIdentifier = parameters.GetOutputFilePathForIdentifier("buildlogtep.json");
        //                            Directory.CreateDirectory(Path.GetDirectoryName(outputFilePathForIdentifier));
        //                            File.WriteAllText(parameters.GetOutputFilePathForIdentifier("buildlogtep.json"), buildLog.FormatForTraceEventProfiler());
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    long maximumCacheSize = (long)ScriptableBuildPipeline.maximumCacheSize * 1073741824L;
        //    BuildCache.PruneCache_Background(maximumCacheSize);
        //    return returnCode;
        //}



    }
}