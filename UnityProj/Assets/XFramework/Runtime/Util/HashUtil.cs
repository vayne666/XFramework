using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace XFramework {

    public class HashUtil {

        public static string Md5ByFile(string filePath) {
            if (!File.Exists(filePath)) return string.Empty;
            var data = File.ReadAllBytes(filePath);
            return Md5(data);
        }

        public static string Md5(string data) {
            return Md5(GetUtf8Data(data));
        }

        public static string Md5(byte[] data) {
            var crypto = MD5.Create();
            var hash = crypto.ComputeHash(data);
            var stringBuilder = new StringBuilder();
            foreach (var t in hash) {
                stringBuilder.Append(t.ToString("x2"));
            }

            return stringBuilder.ToString().ToLower();
        }

        public static string Sha1(string data) {
            return Sha1(GetUtf8Data(data));
        }

        public static string Sha1(byte[] data) {
            var sha1 = SHA1.Create();
            var hash = sha1.ComputeHash(data);
            var stringBuilder = new StringBuilder();
            foreach (var t in hash) {
                stringBuilder.Append(t.ToString("x2"));
            }

            return stringBuilder.ToString().ToLower();
        }

        public static string Crc(string data) {
            return string.Empty;
        }

        public static string Crc(byte[] data) {
            return string.Empty;
        }

        public static string SpookyHashFile(string filePath) {
            if (!File.Exists(filePath)) return string.Empty;
            var data = File.ReadAllBytes(filePath);
            return SpookyHash(data);
        }

        public static string SpookyHash(string data) {
            return SpookyHash(GetUtf8Data(data));
        }

        public static string SpookyHash(byte[] data) {
            Hash128 hash128 = new();
            HashUtilities.ComputeHash128(data,ref hash128);
            return hash128.ToString();
        }

        private static byte[] GetUtf8Data(string data) {
            return Encoding.UTF8.GetBytes(data);
        }

        private static string ToString(byte[] hashBytes) {
            string result = BitConverter.ToString(hashBytes);
            result = result.Replace("-","");
            return result.ToLower();
        }
    }
}