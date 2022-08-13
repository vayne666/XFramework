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


        Dictionary<string, FileVerData> oldFileVerData = null;
        List<FileVerData> nextFileVerDatas = null;
        List<string> changeFiles;
        VersionCode oldVersion;
        VersionCode nextVersion;
        public ReturnCode Run() {

            changeFiles = new List<string>(256);

            //var bundlePath = EditorUtil.AssetParentPath + "Bundle/" + m_BuildBundleParam.channel;
            GetVersionCode();
            GetOldFileVerDatas();



            nextFileVerDatas = new List<FileVerData>(oldFileVerData != null ? oldFileVerData.Count : 1024);
            foreach (var item in m_BuildResults.BundleInfos) {
                string name = item.Key.Replace("\\", "/");
                var file = GetNextFileVer(name);
                nextFileVerDatas.Add(file);
            }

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

            var nextVersionStr = nextVersion.version.ToString();
            string channelRoot = EditorUtil.AssetParentPath + EditorConst.UpdatepDirectory + m_BuildBundleParam.channel + "/";
            string nextRoot = channelRoot + nextVersionStr + "/";

            if (!Directory.Exists(channelRoot)) Directory.CreateDirectory(channelRoot);

            var json = LitJson.JsonMapper.ToJson(nextFileVerDatas);

            //10000000fileverdata.bin
            File.WriteAllBytes(channelRoot + nextVersionStr + AppConst.FileVerData, byteBuff.Bytes);
            File.WriteAllText(channelRoot + nextVersionStr + AppConst.FileVerData + ".json", json);

            //fileverdata.bin
            File.WriteAllBytes(channelRoot + AppConst.FileVerData, byteBuff.Bytes);
            File.WriteAllText(channelRoot + AppConst.FileVerData + ".json", json);

            //version
            File.WriteAllText(channelRoot + AppConst.VersionName, nextVersionStr);

            CopyChangeFiles(nextRoot);
            XFrame.FileUtil.Copy(m_Parameters.GetOutputFilePathForIdentifier(AppConst.Manifest), channelRoot + AppConst.Manifest);
            return ReturnCode.Success;
        }

        private void GetVersionCode() {
            oldVersion = new VersionCode();
            nextVersion = new VersionCode();
            oldVersion = BuildTools.GetVersionCode(m_BuildBundleParam.channel);
            if (oldVersion.version == 0) {
                nextVersion.version = 10000000;
            } else {
                if (m_BuildBundleParam.isRebuildCurVersion) {
                    nextVersion.version = oldVersion.version;
                } else {
                    nextVersion.version = m_BuildBundleParam.isForceInstall ?
                        10000000 + (oldVersion.MidValue + 1) * 10000 : oldVersion.version + 1;
                }
            }
        }

        private void GetOldFileVerDatas() {
            if (oldVersion.version == 0) return;
            var bytes = BuildTools.GetFileVerData(m_BuildBundleParam.channel, oldVersion.version.ToString());
            if (bytes != null) {
                ByteBuff byteBuff = new ByteBuff(bytes);
                var len = byteBuff.ReadInt();
                oldFileVerData = new Dictionary<string, FileVerData>(len);
                for (int i = 0; i < len; i++) {
                    FileVerData fileVerData = new FileVerData();
                    fileVerData.Deserializable(byteBuff);
                    oldFileVerData[fileVerData.name] = fileVerData;
                }

            }
        }

        private void CopyChangeFiles(string destRoot) {
            if (Directory.Exists(destRoot)) {
                Directory.Delete(destRoot, true);
            }
            Directory.CreateDirectory(destRoot);
            foreach (var item in changeFiles) {
                var dest = destRoot + item;
                XFrame.FileUtil.Copy(m_Parameters.GetOutputFilePathForIdentifier(item), dest);
            }
        }

        private FileVerData GetNextFileVer(string name) {
            var path = m_Parameters.GetOutputFilePathForIdentifier(name);
            FileInfo fileInfo = new FileInfo(path);
            var size = fileInfo.Length;
            var mds = HashUtil.Md5ByFile(path);
            if (oldFileVerData == null || !oldFileVerData.TryGetValue(name, out var file)) {
                file = new FileVerData();
            }
            if (file.md5 != mds) {
                file.name = name;
                file.md5 = mds;
                file.version = nextVersion.version;
                file.size = (int)size;
                changeFiles.Add(name);
            }
            return file;
        }

    }
}