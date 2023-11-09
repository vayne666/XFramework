using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace XFramework {

    public enum UpdateType {
        None,
        Force,  //强制大版本更新
        Res,    //资源更新
    }

    public enum UpdateStatus {
        None,
        CheckAppInfo,   //检查包信息，是否允许更新等
        CheckLocalVersion, //加载本地版本文件
        CheckServerVersion, //下载服务器版本文件
        VersionCompare, //对比版本文件
        CheckPatch, //检查补丁
        DownLoadUpdateFile, //下载更新的文件
        UpdateComplete, //更新完成
        PreloadAsset,//预加载资源
        AllComplete, //全部流程结束
        UpdateFailed, //更新失败，退出
    }

    public enum UpdateErrorType {
        NotNetWork, //没网
        NetworkError, //网络异常
        SaveFileError, //保存文件异常，空间不足
    }

    [Manager]
    public class VersionMgr : Manager<VersionMgr>, IManager, ILog {
        public Action<UpdateType> onCheckUpdate;
        public Action<UpdateErrorType> onError;
        public Action onComplete;
        public Action<long,long> onProgress;
        public Action<int,int> onCountProgress;
        public Action<UpdateStatus> onStatusChange;

        //正式显示的版本号
        //{installVersion.appBaseVersion}.{installVersion.appBaseVersion.appVersion}.{serverVersion.resVersion}
        private string cdnUrl;

        private UnityWebRequest request;
        private UpdateStatus updateStatus;
        private VersionData installVersion, localVersion, serverVersion;
        private PatchData localPatchData, serverPatchData;
        private UnityWebLoaderGroup webLoaderGroup;
        private List<WebFileInfo> downLoadFiles;
        private bool isSaveVersion;
        private bool isDownFullPackge;
        private string patchDataStr;

        public void OnCreate() {
        }

        public string Tag => "VersionMgr";

        public bool SetServerVersion(string data) {
            return false;
        }

        public void StartUpdate() {
            cdnUrl = ChannelConfig.Ins.Current.cdnUrl;
            XEngine.Tick.OnTick += Update;
            ChangeStatus(UpdateStatus.CheckAppInfo);
            if (!OnBeforeUpdate()) {
                OnUpdateError(UpdateErrorType.NotNetWork,string.Empty);
            }
        }

        private void Update() {
            switch (updateStatus) {
                case UpdateStatus.None:
                    break;

                case UpdateStatus.CheckAppInfo:
                    CheckAppInfo();
                    break;

                case UpdateStatus.CheckLocalVersion:
                    CheckLocalVersion();
                    break;

                case UpdateStatus.CheckServerVersion:
                    CheckServerVersion();
                    break;

                case UpdateStatus.VersionCompare:
                    VersionCompare();
                    break;

                case UpdateStatus.CheckPatch:
                    CheckPatch();
                    break;

                case UpdateStatus.DownLoadUpdateFile:
                    DownLoadUpdateFile();
                    break;

                case UpdateStatus.UpdateComplete:
                    UpdateComplete();
                    break;

                case UpdateStatus.PreloadAsset:
                    PreloadAsset();
                    break;

                case UpdateStatus.AllComplete:
                    AllComplete();
                    break;

                case UpdateStatus.UpdateFailed:
                    break;
            }
        }

        private void CheckAppInfo() {
            if (request == null) {
                string url = cdnUrl + GameConfig.Ins.buildTime;
                this.Info($"CheckAppInfo url:{url}");
                CreateRequest(url);
            }
            if (!request.isDone) return;
            if (request.result == UnityWebRequest.Result.Success) {
                GameConfig.Ins.SetPackageData(request.downloadHandler.text);
            }
            if (GameConfig.Ins.IsReview) {
                ChangeStatus(UpdateStatus.UpdateComplete);
            } else {
                ChangeStatus(UpdateStatus.CheckLocalVersion);
            }
        }

        private void CheckLocalVersion() {
            LoadInstallVersion();
            LoadLocalVersion();
            ChangeStatus(UpdateStatus.CheckServerVersion);
        }

        private void CheckServerVersion() {
            if (request == null) {
                string url = cdnUrl + AppConst.VersionName;
                this.Info($"CheckServerVersion url:{url}");
                CreateRequest(url);
            }
            if (!request.isDone) return;
            if (request.result == UnityWebRequest.Result.Success) {
                serverVersion = new VersionData(request.downloadHandler.text);
                ChangeStatus(UpdateStatus.VersionCompare);
            } else {
                OnUpdateError(UpdateErrorType.NetworkError,request.error);
            }
            isSaveVersion = true;
        }

        private void VersionCompare() {
            var updateType = CheckUpdate();
            switch (updateType) {
                case UpdateType.None:
                    ChangeStatus(UpdateStatus.UpdateComplete);
                    break;

                case UpdateType.Res:
                    ChangeStatus(UpdateStatus.CheckPatch);
                    break;

                case UpdateType.Force:
                    ChangeStatus(UpdateStatus.None);
                    break;
            }
        }

        private void CheckPatch() {
            if (request == null) {
                string url = cdnUrl + AppConst.PatchData;
                this.Info($"CheckPatch url:{url}");
                CreateRequest(url);
            }
            if (!request.isDone) return;
            if (request.result == UnityWebRequest.Result.Success) {
                var text = request.downloadHandler.text;
                patchDataStr = text;
                serverPatchData = XJsonUtil.ToObject<PatchData>(text);
                LoadLocalPatch();
                PatchCompare();
            } else {
                OnUpdateError(UpdateErrorType.NetworkError,request.error);
            }
        }

        private void DownLoadUpdateFile() {
            if (webLoaderGroup == null) {
                webLoaderGroup = new UnityWebLoaderGroup(downLoadFiles);
                webLoaderGroup.SrartDownload();
                webLoaderGroup.onAllComplete = OnDownloadComplete;
                webLoaderGroup.onCountProgress = OnCountProgress;
                webLoaderGroup.onSizeProgress = OnSizeProgress;
            }
            webLoaderGroup.Tick();
        }

        private void UpdateComplete() {
            if (isSaveVersion) {
                XFileUtil.Save(AppConst.CachePath + AppConst.VersionName,serverVersion.ToString());
            }
            if (isDownFullPackge) {
                PlayerPrefs.SetInt(installVersion.ToString(),1);
                PlayerPrefs.Save();
            }

            ChangeStatus(UpdateStatus.PreloadAsset);
        }

        private void PreloadAsset() {
            ResManifest.Ins.LoadLocalManifest();
            I18nManager.Ins.LoadLocalData();
            ChangeStatus(UpdateStatus.AllComplete);
        }

        private void AllComplete() {
            ChangeStatus(UpdateStatus.None);
            //更新流程结束
            XEngine.Tick.OnTick -= Update;
            OnUpdaerComplete();
        }

        private void PatchCompare() {
            downLoadFiles = new List<WebFileInfo>();
            foreach (var item in serverPatchData.files) {
                //本地不存在，并且不在首包
                if ((localPatchData == null || !localPatchData.IsExitFile(item.name,item.hash)) && !AppSourceConfig.Ins.IsExists(item.name)) {
                    downLoadFiles.Add(CreateWebFileInfo(item.name,item.hash,item.size));
                }
            }
            if (downLoadFiles.Count > 0) {
                this.Info($"DownLoadFiles Count:{downLoadFiles.Count}");
                ChangeStatus(UpdateStatus.DownLoadUpdateFile);
            } else {
                ChangeStatus(UpdateStatus.UpdateComplete);
            }
        }

        private void LoadInstallVersion() {
            var text = Resources.Load<TextAsset>(Path.GetFileNameWithoutExtension(AppConst.VersionName));
            installVersion = new VersionData(text.text);
            this.Info($"LoadInstallVersion:{installVersion}");
        }

        private void LoadLocalVersion() {
            var str = XFileUtil.ReadAllText(AppConst.CachePath + AppConst.VersionName);
            localVersion = string.IsNullOrEmpty(str) ? installVersion : new VersionData(str);
            this.Info($"LoadLocalVersion:{localVersion}");
        }

        public UpdateType CheckUpdate() {
            if (installVersion.appBaseVersion < serverVersion.appBaseVersion) {
                this.Info("强制更新");
                return UpdateType.Force;
            }
            if (localVersion.resVersion < serverVersion.resVersion) {
                this.Info("小版本更新");
                return UpdateType.Res;
            }
            if (CheckFullPackage()) {
                this.Info("下载完成包更新");
                isDownFullPackge = true;
                return UpdateType.Res;
            }
            return UpdateType.None;
        }

        private void CreateRequest(string url) {
            if (request != null) {
                request.Dispose();
            }
            request = UnityWebRequest.Get(url);
            request.timeout = 3000;
            request.SendWebRequest();
        }

        private void ChangeStatus(UpdateStatus status) {
            this.Info($"ChangeStatus:{status.ToString()}");
            updateStatus = status;
            onStatusChange?.Invoke(status);
            request?.Dispose();
            request = null;
        }

        private void LoadLocalPatch() {
            var path = AppConst.CachePath + AppConst.PatchData;
            if (File.Exists(path)) {
                localPatchData = XJsonUtil.ToObject<PatchData>(File.ReadAllText(path));
            }
        }

        //Event

        private void OnUpdateError(UpdateErrorType errorType,string msg) {
            this.Error($"Update Error: error type:{errorType},msg:{msg}");
            onError?.Invoke(errorType);
            ChangeStatus(UpdateStatus.UpdateFailed);
            XEngine.Tick.OnTick -= Update;
        }

        private void OnUpdaerComplete() {
            onComplete?.Invoke();
        }

        private bool OnBeforeUpdate() {
            if (!SystemUtil.IsNetwork()) {
                OnUpdateError(UpdateErrorType.NotNetWork,string.Empty);
                return false;
            }
            return true;
        }

        private void OnUpdateComplete() {
            onComplete?.Invoke();
        }

        private WebFileInfo CreateWebFileInfo(string name,string hash,long size) {
            var url = cdnUrl + name;
            var savePath = AppConst.CachePath + name;
            return new WebFileInfo(url,savePath,size,hash);
        }

        #region Download Event

        private void OnDownloadComplete() {
            XFileUtil.Save(AppConst.CachePath + AppConst.PatchData,patchDataStr);
            ChangeStatus(UpdateStatus.UpdateComplete);
        }

        private void OnDownloadError() {
            OnUpdateError(UpdateErrorType.NetworkError,"OnDownloadError");
        }

        private void OnSizeProgress(long cur,long total) {
            onProgress?.Invoke(cur,total);
        }

        private void OnCountProgress(int cur,int total) {
        }

        #endregion Download Event

        private bool CheckFullPackage() {
            if (!GameConfig.Ins.isAllAsset) {
                return installVersion.resVersion == serverVersion.resVersion && PlayerPrefs.GetInt(installVersion.ToString()) == 0;
            }

            return false;
        }
    }
}