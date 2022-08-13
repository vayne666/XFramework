using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;

namespace XEditor {
    internal class CreateBundleInfoTask : IBuildTask {
        public int Version => 1;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;
        [InjectContext(ContextUsage.In, true)] IBundleBuildResults m_BuildResults;
        [InjectContext(ContextUsage.In, true)] private IBuildLogger m_Log;
        private const string FileExt = ".bundleinfos";
        public ReturnCode Run() {

            Dictionary<string, string> oldBundles = CheckLast();

            StringBuilder stringBuilder = new();
            List<string> changeFiles = new List<string>();
            foreach (var item in m_BuildResults.BundleInfos) {
                string bundleName = item.Key.Replace("\\", "/");
                stringBuilder.AppendLine($"{bundleName}|{item.Value.Hash}");
                if (IsChange(oldBundles, bundleName, item.Value.Hash.ToString())) {
                    changeFiles.Add(bundleName);
                }
            }
            if (changeFiles.Count <= 0) {
                m_Log.AddEntry(LogLevel.Info, "not change file");
                return ReturnCode.SuccessNotRun;
            }
            SaveFile(stringBuilder.ToString());
            CoyFiles(changeFiles);
            return ReturnCode.Success;
        }

        private Dictionary<string, string> CheckLast() {
            Dictionary<string, string> bundles = null;
            var files = XFrame.FileUtil.GetFilesByPath(m_Parameters.GetOutputFilePathForIdentifier(""), "*" + FileExt, SearchOption.TopDirectoryOnly);
            int lastFileTime = 0;
            string lastFileName = string.Empty;
            foreach (var file in files) {
                if (int.TryParse(Path.GetFileNameWithoutExtension(file), out var res)) {
                    if (res > lastFileTime) {
                        lastFileTime = res;
                        lastFileName = file;
                    }
                }
            }

            if (lastFileTime != 0) {
                var oldFileLines = File.ReadAllLines(lastFileName);
                bundles = new Dictionary<string, string>();
                foreach (var line in oldFileLines) {
                    if (!string.IsNullOrEmpty(line)) {
                        var strs = line.Split('|');
                        if (strs.Length == 2) {
                            bundles[strs[0]] = strs[1];
                        }
                    }

                }
            }
            return bundles;
        }


        /// <summary>
        /// frist or cahnge or add
        /// </summary>
        /// <param name="bundles"></param>
        /// <param name="bundle"></param>
        /// <param name="hash"></param>
        /// <returns></returns>
        private bool IsChange(Dictionary<string, string> bundles, string bundle, string hash) {
            if (bundles == null) return true;
            if (bundles.TryGetValue(bundle, out var result)) {
                return result != hash;
            }
            return true;
        }

        private void SaveFile(string cotent) {
            var time = (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / 10000000;
            var fileName = time.ToString() + FileExt;
            XFrame.FileUtil.Save(m_Parameters.GetOutputFilePathForIdentifier(fileName), cotent);
        }

        private void CoyFiles(List<string> bundles) {
            var destRoot = EditorUtil.AssetParentPath + "BundleUpdateTemp/";
            XFrame.FileUtil.DeleteDirectory(destRoot);
            foreach (var bundle in bundles) {
                var scr = m_Parameters.GetOutputFilePathForIdentifier(bundle);
                var dest = destRoot + bundle;
                XFrame.FileUtil.Copy(scr, dest);
            }
        }
    }
}
