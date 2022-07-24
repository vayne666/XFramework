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

        public static void CreateDirectory(string filePath) {
            string dirPath = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(dirPath)) {
                Directory.CreateDirectory(dirPath);
            }
        }
        public static void SaveFile(string filePath, byte[] bytes) {
            CreateDirectory(filePath);
            File.WriteAllBytes(filePath, bytes);
        }
        public static void SaveFile(string filePath, string content) {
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
    }
}