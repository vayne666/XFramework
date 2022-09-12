using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace XFrame {

    public enum UpdateType {
        None,
        Force,  //强制大版本更新
        Res,    //资源更新
    }


    public enum UpdateStatus {
        None,
        CheckAppInfo,   //检查包信息，是否允许更新等
        CheckLocalVersion, //加载本地版本文件
        //CheckStreamingFiles, //加载包体文件
        CheckServerVersion, //下载服务器版本文件
        VersionCompare, //对比版本文件
        CheckPatch, //检查补丁
        DownLoadUpdateFile, //下载更新的文件
        UpdateOnComplete, //更新完成
        UpdateFailed, //更新失败，退出
    }

    public enum UpdateErrorType {
        None,
        NotNetWork, //网络异常
        NetworkError, //网络异常
        SaveFileError,
    }


    public class VersionManager : ILog {

        public Action<UpdateType> onCheckUpdate;
        public Action onError;
        public Action onComplete;
        public Action<float> onProgress;
        public Action<UpdateStatus> onStatusChange;

        private string cdnUrl;
        UnityWebRequest request;
        UpdateStatus updateStatus;

        VersionData installVersion;
        VersionData localVersion;
        VersionData serverVersion;
        string[] appInfos;
        public string Tag => "VersionManager";

        public void Init() {
            cdnUrl = GameConfig.Instance.cdn;
        }

        public void CheckUpdate() {
            if (!GameConfig.Instance.isHotUpdate) {
                onCheckUpdate?.Invoke(UpdateType.None);
            } else {
                CheckAppInfo();
            }




        }

        private void CheckAppInfo() {
            string url = cdnUrl + GameConfig.Instance.buildTime;
            this.LogInfo($"CheckAppInfo url:{url}");
            CreateRequest(url);
            ChangeStatus(UpdateStatus.CheckAppInfo);
        }
        private void CheckAppInfoComplete() {
            var text = request.downloadHandler.text;
            appInfos = text.Split(';');
            if (string.IsNullOrEmpty(text) || appInfos[0] == "1") {
                CheckVersion();
            } else {

            }
        }


        private void CheckVersion() {
            var text = Resources.Load<TextAsset>(AppConst.VersionName);
            installVersion = new VersionData(text.text);
            var str = FileUtil.ReadAllText(AppConst.CachePath + AppConst.VersionName);
            installVersion = string.IsNullOrEmpty(str) ? installVersion : new VersionData(str);

            CreateRequest(cdnUrl + AppConst.VersionName);
            updateStatus = UpdateStatus.CheckServerVersion;
        }

        private void OnLoadServerVersion() {
            var text = request.downloadHandler.text;
            if (string.IsNullOrEmpty(text)) {
                UpdateError(UpdateErrorType.NetworkError, "load version error");
                return;
            }
            serverVersion = new VersionData(text);
            if (installVersion.appVersion < serverVersion.appVersion) {
                OnForceUpdate();
            } else {

            }
        }





        void Tick() {
            if (request == null) return;
            if (request.result > UnityWebRequest.Result.Success) {
                UpdateError(UpdateErrorType.NetworkError, request.error);
            }
            if (!request.isDone) return;
            switch (updateStatus) {
                case UpdateStatus.None:
                    break;
                case UpdateStatus.CheckAppInfo:

                    break;
                case UpdateStatus.CheckLocalVersion:
                    break;
                case UpdateStatus.CheckServerVersion:
                    break;
                case UpdateStatus.VersionCompare:
                    break;
                case UpdateStatus.CheckPatch:
                    break;
                case UpdateStatus.DownLoadUpdateFile:
                    break;
                case UpdateStatus.UpdateOnComplete:
                    break;
                case UpdateStatus.UpdateFailed:
                    break;
            }
        }

        private void OnForceUpdate() {
            //强制更新
        }







        private void CreateRequest(string url) {
            if (request != null) {
                request.Dispose();
            }
            request = UnityWebRequest.Get(url);
            request.SendWebRequest();
        }

        private void ChangeStatus(UpdateStatus status) {
            updateStatus = status;
            onStatusChange?.Invoke(status);
        }

        private void UpdateError(UpdateErrorType errorType, string msg) {
            this.LogError($"Update Error: error type:{errorType},msg:{msg}");
            if (request != null) {
                request.Dispose();
                request = null;
            }
        }

        private void UpdateComplete() {

        }
    }
}