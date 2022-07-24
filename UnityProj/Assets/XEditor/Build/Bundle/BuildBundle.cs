using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Content;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEditor.Build.Pipeline.Tasks;
using BuildCompression = UnityEngine.BuildCompression;

namespace XEditor {
    public class BuildBundle {
        private const string AssetRoot = "Assets/Res";
        private const string BundleExt = ".Bunle";


        [MenuItem("Vayne/TestBuild")]
        public static void TestBuild() {
            BuildBundleParam param = new BuildBundleParam();

            var path = EditorUtil.AssetParentPath + "Bundle";
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            Debug.Log("build path:" + path);
            var tasks = CreateBuildTask();
            var builds = CreateBundleBuildByConfig();
            var targetPlatform = BuildTarget.StandaloneWindows64;
            CompatibilityBuildPipeline.BuildAssetBundles(path, BuildAssetBundleOptions.ChunkBasedCompression,
                BuildTarget.StandaloneWindows64);
            var group = BuildPipeline.GetBuildTargetGroup(targetPlatform);
            var parameters = new BundleBuildParameters(targetPlatform, group, path);
            var content = new BundleBuildContent(builds);
            parameters.UseCache = true;
            parameters.BundleCompression = BuildCompression.LZ4;
            parameters.ContentBuildFlags = ContentBuildFlags.None;

            IBundleBuildResults results;
            ReturnCode exitCode = ContentPipeline.BuildAssetBundles(parameters, content, out results, tasks);
            Debug.Log("build complete:" + exitCode.ToString());
            if (results != null) {
                foreach (var writeResult in results.WriteResults) {
                    Debug.Log($"key:{writeResult.Key} value:{writeResult.Value.resourceFiles[0].fileName}");
                }
            }

            // return null;

            //var manifest = ScriptableObject.CreateInstance<CompatibilityAssetBundleManifest>();
            // manifest.SetResults(results.BundleInfos);
            //File.WriteAllText(parameters.GetOutputFilePathForIdentifier(Path.GetFileName(outputPath) + ".manifest"),
            //  manifest.ToString());
            //return manifest;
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
            list.Add(new CheckDependency());
            //list.Add(new StripUnusedSpriteSources()); //剔除图集散图
            list.Add(new PostDependencyCallback());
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
            return list;
        }

        private static IList<IBuildTask> CreateBuildTask(bool shaderTask, bool monoscriptTask) {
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

            if (monoscriptTask) {
                list.Add(new CreateMonoScriptBundle("UnityMonoScripts.bundle"));
            }

            list.Add(new PostDependencyCallback());
            list.Add(new GenerateBundlePacking());
            if (shaderTask || monoscriptTask) {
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


        private static List<AssetBundleBuild> CreateBundleBuildByConfig() {
            var config = BundleConfig.Instance;
            var builds = new List<AssetBundleBuild>();
            if (config.items != null) {
                foreach (BundleConfigItem item in config.items) {
                    switch (item.packType) {
                        case PackType.Single:
                            GetBuildBySingle(item, builds);
                            break;
                        case PackType.Folder:
                            GetBuildByFolder(item, builds);
                            break;
                        case PackType.FolderRecursively:
                            break;
                        default:
                            break;
                    }
                }
            }

            return builds;
        }

        private static void GetBuildBySingle(BundleConfigItem item, List<AssetBundleBuild> builds) {
            var files = XFrame.FileUtil.GetFilesByPath(item.path, item.searchType, SearchOption.AllDirectories);
            foreach (var file in files) {
                var path = FileUtil.GetLogicalPath(file);
                var build = new AssetBundleBuild();
                build.assetNames = new string[] { path };
                build.assetBundleName = GetBundleName(path, item.packType);
                builds.Add(build);
            }
        }


        private static void GetBuildByFolder(BundleConfigItem item, List<AssetBundleBuild> builds) {
            var files = XFrame.FileUtil.GetFilesByPath(item.path, item.searchType, SearchOption.AllDirectories);
            var build = new AssetBundleBuild();
            build.assetNames = new string[files.Length];
            for (var i = 0; i < files.Length; i++) {
                var logicPath = FileUtil.GetLogicalPath(files[i]);
                build.assetNames[i] = logicPath;
            }

            build.assetBundleName = "";
            builds.Add(build);
        }


        private static string GetBundleName(string assetName, PackType packType) {
            if (!assetName.StartsWith(AssetRoot)) return string.Empty;
            var name = assetName.Substring(11);
            name = name.Substring(0, name.LastIndexOf(".", StringComparison.Ordinal));
            UnityEngine.Debug.Log(name);
            switch (packType) {
                case PackType.Single:
                    return name + BundleExt;
                    break;
                case PackType.Folder:
                    return $"{name.Substring(11)}{BundleExt}";
                    break;
                case PackType.FolderRecursively:
                    return $"{name.Substring(11)}{BundleExt}";
                    break;
                default:
                    return $"{name.Substring(11)}{BundleExt}";
            }
        }

        private static string GetBundleName(string assetName) {
            var ext = Path.GetExtension(assetName);
            if (string.IsNullOrEmpty(ext)) {
                return assetName + Path.GetFileNameWithoutExtension(assetName) + BundleExt;
            }
            else {
                return assetName + BundleExt;
            }

            return string.Empty;
        }
    }
}