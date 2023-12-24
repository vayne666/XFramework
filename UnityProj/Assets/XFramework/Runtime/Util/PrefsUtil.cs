using UnityEngine;

namespace XFramework {

    public class PrefsUtil {
        private static string Prefix = "XFramework";

        public static void Init(string keyPrefix) {
            Prefix = keyPrefix;
        }

        public static float GetFloat(string key) {
            return PlayerPrefs.GetFloat(GetKey(key));
        }

        public static float GetFloat(string key,float defaultValue) {
            return PlayerPrefs.GetFloat(GetKey(key),defaultValue);
        }

        public static int GetInt(string key) {
            return PlayerPrefs.GetInt(GetKey(key));
        }

        public static int GetInt(string key,int defaultValue) {
            return PlayerPrefs.GetInt(GetKey(key),defaultValue);
        }

        public static string GetString(string key) {
            return PlayerPrefs.GetString(GetKey(key));
        }

        public static string GetString(string key,string defaultValue) {
            return PlayerPrefs.GetString(GetKey(key),defaultValue);
        }

        public static bool HasKey(string key) {
            return PlayerPrefs.HasKey(GetKey(key));
        }

        public static void SetFloat(string key,float value) {
            PlayerPrefs.SetFloat(GetKey(key),value);
        }

        public static void SetInt(string key,int value) {
            PlayerPrefs.SetInt(GetKey(key),value);
        }

        public static void SetIntAndSave(string key,int value) {
            PlayerPrefs.SetInt(GetKey(key),value);
            Save();
        }

        public static void SetString(string key,string value) {
            PlayerPrefs.SetString(GetKey(key),value);
        }

        public static void DeleteAll() {
            PlayerPrefs.DeleteAll();
        }

        public static void DeleteKey(string key) {
            PlayerPrefs.DeleteKey(key);
        }

        public static void Save() {
            PlayerPrefs.Save();
        }

        public static string GetKey(string key) {
            return Prefix + "_" + key;
        }
    }
}