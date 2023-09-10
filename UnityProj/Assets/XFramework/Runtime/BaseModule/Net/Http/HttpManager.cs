using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace XFramework {
    public class HttpManager : Singleton<HttpManager> {



        public int TimeOut { get; set; } = 3000;


        public void Tick() {

        }

        public void Get(string url,Action<string> onComplete,Action<long,string> onError) {

        }

        public void Post(string url,string content,Action<string> onComplete,Action<long,string> onError) {
        }


        private IEnumerator GetUrl(string url,Action<string> onComplete,Action<string> onError) {
            using UnityWebRequest www = UnityWebRequest.Get(url);
            yield return www.SendWebRequest();
            if (www.result >= UnityWebRequest.Result.Success || www.responseCode != 200) {
                onError?.Invoke(www.error);
            } else {
                onComplete?.Invoke(www.downloadHandler.text);
            }
        }

        private IEnumerator PostUrl(string url,string postData,Action<string> onComplete,Action<string> onError) {
            using UnityWebRequest www = new UnityWebRequest(url,UnityWebRequest.kHttpVerbPOST);
            byte[] postBytes = System.Text.Encoding.UTF8.GetBytes(postData);
            www.uploadHandler = new UploadHandlerRaw(postBytes);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type","application/json");
            www.timeout = 3;
            yield return www.SendWebRequest();
        }
    }
}

