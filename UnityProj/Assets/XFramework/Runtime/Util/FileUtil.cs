using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace XFramework {
    public class FileUtil {


        public static FileInfo GetFileInfo(string filePath) {
            if (File.Exists(filePath)) {
                return new FileInfo(filePath);
            }

            return null;
        }

        public static long GetFileSize(string filePath) {
            var fileInfo = GetFileInfo(filePath);
            return filePath == null ? 0 : fileInfo.Length;
        }

        public static byte[] ReadAllBytes(string path) {
            if (File.Exists(path)) {
                return File.ReadAllBytes(path);
            }

            return null;
        }

        public static string ReadAllText(string path) {
            if (File.Exists(path)) {
                return File.ReadAllText(path);
            }

            return string.Empty;
        }

        public static void CreateDirectory(string filePath) {
            string dirPath = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(dirPath)) {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static void Save(string filePath, byte[] bytes) {
            CreateDirectory(filePath);
            File.WriteAllBytes(filePath, bytes);
        }

        public static void Save(string filePath, string content) {
            CreateDirectory(filePath);
            File.WriteAllText(filePath, content);
        }

        public static bool Copy(string sourceFilePath, string targetFilePath) {
            if (!File.Exists(sourceFilePath)) return false;
            CreateDirectory(targetFilePath);
            File.Copy(sourceFilePath, targetFilePath, true);
            return true;
        }

        public static bool Move(string sourceFilePath, string targetFilePath) {
            if (!File.Exists(sourceFilePath)) return false;
            CreateDirectory(targetFilePath);
            File.Move(sourceFilePath, targetFilePath);
            return true;
        }

        public static bool Move(string sourceFilePath, string targetFilePath, bool isOverwrite) {
            if (!File.Exists(sourceFilePath)) return false;
            CreateDirectory(targetFilePath);
            if (isOverwrite) {
                DeleteFile(targetFilePath);
            }

            File.Move(sourceFilePath, targetFilePath);
            return true;
        }


        public static string[] GetFiles(string path, string searchType, SearchOption searchOption) {
            if (Directory.Exists(path)) {
                return Directory.GetFiles(path, searchType, searchOption);
            }

            return null;
        }



        public static IEnumerable<string> GetFilesByExts(string path, string[] exts, SearchOption searchOption = SearchOption.AllDirectories) {
            if (!Directory.Exists(path) || exts == null) return null;
            var files = Directory.GetFiles(path, "*", searchOption);
            return files.Where(t => exts.Contains(Path.GetExtension(t)));

        }


        public static Dictionary<string, FileInfo[]> GetFilesAndChildByPath(string path, string searchType) {
            if (Directory.Exists(path)) {
                Dictionary<string, FileInfo[]> allFiles = new Dictionary<string, FileInfo[]>();
                DirectoryInfo info = new DirectoryInfo(path);
                var directoryInfos = info.GetDirectories("*", SearchOption.AllDirectories);

                var rootFiles = info.GetFiles(searchType, SearchOption.TopDirectoryOnly);
                if (rootFiles.Length > 0) allFiles.Add(path, rootFiles);

                foreach (var item in directoryInfos) {
                    var files = item.GetFiles(searchType, SearchOption.TopDirectoryOnly);
                    if (files.Length > 0) allFiles.Add(item.FullName, files);
                }

                return allFiles;
            }

            return null;
        }


        /// <summary>
        /// 删除目录以及所有子目录和文件
        /// </summary>
        /// <param name="path"></param>
        public static void DeleteDirectory(string path) {
            if (Directory.Exists(path)) {
                Directory.Delete(path, true);
            }
        }

        /// <summary>
        /// 删除目录所有文件以及文件夹，不包括自己
        /// </summary>
        /// <param name="path"></param>
        public static void DeleteDirectoryAllFile(string path) {
            if (Directory.Exists(path)) {
                DirectoryInfo dir = new DirectoryInfo(path);
                var dirs = dir.GetDirectories();
                foreach (var item in dirs) {
                    Directory.Delete(item.FullName, true);
                }

                var files = dir.GetFiles();
                foreach (var item in files) {
                    File.Delete(item.FullName);
                }
            }
        }

        public static void DeleteFile(string filePath) {
            if (File.Exists(filePath)) {
                File.Delete(filePath);
            }
        }

        private static string unityProjParentPath;
        public static string UnityProjParentPath {
            get {
                if (string.IsNullOrEmpty(unityProjParentPath)) {
                    unityProjParentPath = (new DirectoryInfo(UnityEngine.Application.dataPath)).Parent.FullName;
                }
                return unityProjParentPath;
            }
        }


        public static string UnityPathToSysPath(string path) {
            return UnityProjParentPath + "/" + path;
        }

        public static string SysPathToUnityPath(string path) {
            int start = path.IndexOf("Assets");
            return path[start..].Replace(@"\", "/");
        }
    }
}