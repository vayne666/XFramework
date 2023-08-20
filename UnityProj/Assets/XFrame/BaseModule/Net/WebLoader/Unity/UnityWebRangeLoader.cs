using System;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
namespace XFrame {
    public class UnityWebRangeLoader : DownloadHandlerScript, ITick, IClear {
        public const string TempName = "temp";

        private int maxReTryCount = 2;
        private int curRetryCount = 0; //当前重试的次数
        private int timeout;
        private UnityWebRequest req;
        private WebFileInfo fileInfo;
        private string tempPath;
        FileStream fileStream;
        private ulong fileLength;


        public WebFileStatus Status { get; private set; }
        public string ErrorMsg => req.error;
        public long CurrentSize;

        public Action<UnityWebRangeLoader> OnError;
        public Action<UnityWebRangeLoader> OnComplete;
        public Action<ulong,ulong> OnProgress;


        public UnityWebRangeLoader() : base(new byte[1024 * 200]) {
        }

        public UnityWebRangeLoader Init(WebFileInfo fileInfo,int maxReTryCount,int timeout = 3000) {
            this.fileInfo = fileInfo;
            tempPath = fileInfo.savePath + TempName;
            this.maxReTryCount = maxReTryCount;
            this.timeout = timeout;
            return this;
        }

        public void Clear() {
            req?.Dispose();
            SaveFile();
            fileStream = null;
            tempPath = string.Empty;
            CurrentSize = 0;
            OnError = null;
            OnComplete = null;
            curRetryCount = 0;
            maxReTryCount = 0;
        }

        public void StartDownLoad() {
            Status = WebFileStatus.DownLoading;
            if (req != null) req.Dispose();
            //Debug.Log($"StartDownLoad==> url:{fileInfo.url}");
            req = UnityWebRequest.Get(fileInfo.url);
            req.timeout = timeout;
            FileUtil.CreateDirectory(tempPath);
            var curLen = CheckTempFile();
            if (curLen > 0) req.SetRequestHeader("Range","bytes=" + curLen + "-");
            fileStream = File.Open(tempPath,FileMode.OpenOrCreate,FileAccess.ReadWrite);
            req.downloadHandler = this;
            req.SendWebRequest();
        }

        /// <summary>
        /// 下载是否完成
        /// </summary>
        public bool IsDone {
            get {
                if (req != null) {
                    return req.isDone;
                }

                return false;
            }
        }

        public bool IsError => req != null && (req.result == UnityWebRequest.Result.ProtocolError || req.error != null);

        private byte[] ByteData => req.downloadHandler.data;
        private string TextData => req.downloadHandler.text;

        public void DownloadComplete() {
            Status = WebFileStatus.DownLoaded;
            SaveFile();
            req.Dispose();
            FileUtil.Move(tempPath,fileInfo.savePath,true);
            Status = WebFileStatus.Success;
            OnComplete?.Invoke(this);
        }

        public void DownloadError() {
            XLog.Error($"DownloadError: url:{this.fileInfo.url},status:{Status.ToString()},error:{req.error}");
            if (curRetryCount >= maxReTryCount) {
                Status = WebFileStatus.NetError;
                OnError?.Invoke(this);
            } else {
                Status = WebFileStatus.DownLoading;
                DownloadReTry(); //尝试重新下载
            }
        }

        public void DownloadReTry() {
            SaveFile();
            curRetryCount++;
            StartDownLoad();
        }

        public void Tick() {
            if (Status == WebFileStatus.DownLoading) {
                CurrentSize = (long)req.downloadedBytes;
                if (IsError) {
                    DownloadError();
                } else {
                    if (IsDone) {
                        DownloadComplete();
                    }
                }
            }
        }

        protected override void ReceiveContentLengthHeader(ulong contentLength) {
            base.ReceiveContentLengthHeader(contentLength);
            fileLength = contentLength;
        }

        protected override bool ReceiveData(byte[] data,int dataLength) {
            try {
                //Debug.LogError($"ReceiveData==>:{fileInfo.savePath} ,{data.Length} ==  " + dataLength);
                fileStream.Write(data,0,dataLength);
                OnProgress?.Invoke(req.downloadedBytes,fileLength);
            } catch (Exception e) {
                Status = WebFileStatus.SaveError;
                Debug.LogError($"ReceiveData==> file write error: {e.Message}");
                DownloadError();
            }

            return true;
        }

        protected override void CompleteContent() {
            Debug.LogError($"CompleteContent==> + savePath:{fileInfo.savePath}");
            DownloadComplete();
        }
        private long CheckTempFile() {
            if (File.Exists(tempPath)) {
                FileInfo fileInfo = new FileInfo(tempPath);
                return fileInfo.Length;
            }
            return 0;
        }
        private void SaveFile() {
            if (fileStream != null) {
                fileStream.Flush();
                fileStream.Close();
                fileStream.Dispose();
                fileStream = null;
            }
        }

    }
}