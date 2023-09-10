using System;
using System.IO;
using UnityEngine.Networking;

namespace XFramework {
    public class UnityWebLoader : ITick {
        private int maxReTryCount = 2;
        private int curRetryCount = 0; //当前重试的次数
        private UnityWebRequest req;
        private WebFileInfo fileInfo;
        public WebFileStatus Status { get; private set; }

        //long tempFileLength;
        /// <summary>
        /// 当前已经下载的大小
        /// </summary>
        public long currentSize;

        public Action<UnityWebLoader> onError;
        public Action<UnityWebLoader> onComplete;

        public bool IsDone => req != null && req.isDone;


        public UnityWebLoader Init(WebFileInfo fileInfo,int reTryCount,int timeout = 3000) {
            this.fileInfo = fileInfo;
            maxReTryCount = reTryCount;
            Status = WebFileStatus.None;
            req?.Dispose();
            req = UnityWebRequest.Get(fileInfo.url);
            req.timeout = timeout;
            return this;
        }

        public void StartDownLoad() {
            Status = WebFileStatus.DownLoading;
            req?.Dispose();
            req?.SendWebRequest();
        }


        public void Tick() {
            if (req == null) return;
            if (Status >= WebFileStatus.Success) return;
            if (req.result == UnityWebRequest.Result.ProtocolError) {
                if (curRetryCount < maxReTryCount) {
                    curRetryCount++;
                    StartDownLoad();
                    return;
                }

                Status = WebFileStatus.NetError;
                Error();
            }

            if (req.isDone) {
                Complete();
            }
        }

        public void Clear() {
            req?.Dispose();
            req = null;
            curRetryCount = 0;
            onError = null;
            onComplete = null;
        }

        private void Error() {
            onError?.Invoke(this);
        }

        private void Complete() {
            Status = WebFileStatus.Saving;
            var data = req.downloadHandler.data;
            if ((fileInfo.fileSize != 0 && fileInfo.fileSize != data.Length) ||
                !string.IsNullOrEmpty(fileInfo.fileHash) && fileInfo.fileHash != HashUtil.Md5(data)) {
                Status = WebFileStatus.FileMismatchError;
                Error();
                return;
            }

            try {
                FileUtil.Save(fileInfo.savePath,data);
                Status = WebFileStatus.Success;
                onComplete?.Invoke(this);

            } catch (IOException ex) {
                XLog.Error($"save file IOException file{fileInfo.savePath},error:{ex.Message}");
                Status = WebFileStatus.SaveError;
                Error();
            }
        }
    }
}