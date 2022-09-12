using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using XFrame;

namespace XEditor {
    internal class CreateVersionTask : IBuildTask {
        public int Version => 1;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;
        [InjectContext(ContextUsage.In, true)] IBundleBuildResults m_BuildResults;
        [InjectContext(ContextUsage.In, true)] private IBuildLogger m_Log;
        [InjectContext(ContextUsage.In)] BuildBundleParam m_BuildBundleParam;


        Dictionary<string, PatchData> oldFileVerData = null;
        List<PatchData> nextFileVerDatas = null;
        List<string> changeFiles;

        VersionData oldVersionData;
        VersionData nextVersionData;



        public ReturnCode Run() {

            changeFiles = new List<string>(256);

            //var bundlePath = EditorUtil.AssetParentPath + "Bundle/" + m_BuildBundleParam.channel;
            GetVersionCode();
            GetOldFileVerDatas();
            CheckChnageFiles();
            //CheckBundleChange();


            if (changeFiles.Count <= 0) {
                m_Log.AddEntry(UnityEditor.Build.Pipeline.Interfaces.LogLevel.Info, "not change file");
                return ReturnCode.SuccessNotRun;
            }


            ByteBuff byteBuff = new ByteBuff();
            var len = nextFileVerDatas.Count;
            byteBuff.WriteInt(len);
            for (int i = 0; i < len; i++) {
                nextFileVerDatas[i].Serializable(byteBuff);
            }

            var nextVersionStr = nextVersionData.resVersion.ToString();
            string channelRoot = EditorUtil.AssetParentPath + EditorConst.UpdatepDirectory + m_BuildBundleParam.channel + "/";
            string tempRoot = EditorUtil.AssetParentPath + EditorConst.UpdateTempDirectory + m_BuildBundleParam.channel + "/";
            string nextRoot = channelRoot + nextVersionStr + "/";

            if (!Directory.Exists(channelRoot)) Directory.CreateDirectory(channelRoot);

            var json = LitJson.JsonMapper.ToJson(nextFileVerDatas);

            //10000000fileverdata.bin
            File.WriteAllBytes(channelRoot + nextVersionStr + AppConst.PatchData, byteBuff.Bytes);
            File.WriteAllText(channelRoot + nextVersionStr + AppConst.PatchData + ".json", json);

            //fileverdata.bin
            File.WriteAllBytes(channelRoot + AppConst.PatchData, byteBuff.Bytes);

            //version
            File.WriteAllText(channelRoot + AppConst.VersionName, nextVersionData.ToString());



            XFrame.FileUtil.Copy(m_Parameters.GetOutputFilePathForIdentifier(AppConst.Manifest), channelRoot + AppConst.Manifest);

            XFrame.FileUtil.DeleteDirectoryAllFile(nextRoot);
            XFrame.FileUtil.DeleteDirectoryAllFile(tempRoot);

            CopyChangeFiles(nextRoot, tempRoot + nextVersionStr + "/");

            XFrame.FileUtil.Copy(channelRoot + AppConst.PatchData, tempRoot + AppConst.PatchData);
            XFrame.FileUtil.Copy(channelRoot + AppConst.VersionName, tempRoot + AppConst.VersionName);
            XFrame.FileUtil.Copy(channelRoot + AppConst.Manifest, tempRoot + AppConst.Manifest);
            return ReturnCode.Success;
        }

        private void GetVersionCode() {
            oldVersionData = BuildTools.GetVersionData(m_BuildBundleParam.channel);
            nextVersionData = new VersionData();
            if (oldVersionData != null) {
                nextVersionData.appVersion = m_BuildBundleParam.isForceInstall ? oldVersionData.appVersion + 1
                    : oldVersionData.appVersion;
                if (m_BuildBundleParam.isRebuildCurVersion) {
                    nextVersionData.resVersion = oldVersionData.resVersion;
                    oldVersionData.resVersion = oldVersionData.resVersion - 1;
                } else {
                    nextVersionData.resVersion = oldVersionData.resVersion + 1;
                }
            }
        }

        private void GetOldFileVerDatas() {
            if (oldVersionData == null) return;
            var bytes = BuildTools.GetPatchData(m_BuildBundleParam.channel, oldVersionData.resVersion.ToString());
            if (bytes != null) {
                ByteBuff byteBuff = new ByteBuff(bytes);
                var len = byteBuff.ReadInt();
                oldFileVerData = new Dictionary<string, PatchData>(len);
                for (int i = 0; i < len; i++) {
                    PatchData fileVerData = new PatchData();
                    fileVerData.Deserializable(byteBuff);
                    oldFileVerData[fileVerData.name] = fileVerData;
                }

            }
        }


        private void CheckBundleChange() {
            nextFileVerDatas = new List<PatchData>(oldFileVerData != null ? oldFileVerData.Count : 1024);
            foreach (var item in m_BuildResults.BundleInfos) {
                string name = item.Key.Replace("\\", "/");
                var file = GetNextFileVer(name);
                nextFileVerDatas.Add(file);
            }
        }

        private void CheckChnageFiles() {
            string[] ignoreFiles = new string[] { "buildlogtep.json", AppConst.Manifest + ".json" };
            var root = m_Parameters.GetOutputFilePathForIdentifier("");
            var files = XFrame.FileUtil.GetFiles(root, "*", SearchOption.AllDirectories);

            nextFileVerDatas = new List<PatchData>(oldFileVerData != null ? oldFileVerData.Count : 1024);
            foreach (var item in files) {
                var name = Path.GetFileName(item);
                if (ignoreFiles.Contains(name)) continue;
                var file = GetNextFileVer(Path.GetRelativePath(root, item).Replace('\\', '/'));
                nextFileVerDatas.Add(file);
            }
        }


        private void CheckRawAssetsChange() {

        }

        private void CopyChangeFiles(string destRoot, string tempRoot) {
            foreach (var item in changeFiles) {
                var dest = destRoot + item;
                var temp = tempRoot + item;
                XFrame.FileUtil.Copy(m_Parameters.GetOutputFilePathForIdentifier(item), dest);
                XFrame.FileUtil.Copy(m_Parameters.GetOutputFilePathForIdentifier(item), temp);

            }
        }


        private PatchData GetNextFileVer(string name) {
            var path = m_Parameters.GetOutputFilePathForIdentifier(name);
            FileInfo fileInfo = new FileInfo(path);
            var size = fileInfo.Length;
            var mds = HashUtil.Md5ByFile(path);
            if (oldFileVerData == null || !oldFileVerData.TryGetValue(name, out var file)) {
                file = new PatchData();
            }
            if (file.md5 != mds) {
                file.name = name;
                file.md5 = mds;
                file.version = nextVersionData.resVersion;
                file.size = (int)size;
                changeFiles.Add(name);
            }
            return file;
        }

    }
}