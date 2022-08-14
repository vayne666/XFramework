using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
namespace XFrame {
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

        public static string[] GetFilesByPath(string path, string searchType, SearchOption searchOption) {
            if (Directory.Exists(path)) {
                return Directory.GetFiles(path, searchType, searchOption);
            }

            return null;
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
    }
}