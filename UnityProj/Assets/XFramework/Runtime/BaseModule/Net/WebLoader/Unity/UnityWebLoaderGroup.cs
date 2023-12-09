using System;
using System.Collections.Generic;

namespace XFramework {

    public class UnityWebLoaderGroup : ITick {
        private readonly List<WebFileInfo> files;
        private int totalCount; //文件总数
        private int currentCount; //当前已下载数量
        private long totalSize; //文件总大小
        private long currentSize; //当前已下载大小
        private long completeSize; //已经下载完成的大小

        public int MaxDownloadCount = 10; //最大同时下载个数
        public int retryCount = 2; //重试次数
        private bool isDownloading = false;
        private List<UnityWebRangeLoader> downloads = new List<UnityWebRangeLoader>();

        public Action<int,int> onCountProgress;
        public Action<long,long> onSizeProgress;
        public Action onAllComplete;
        public Action onError;

        public UnityWebLoaderGroup(List<WebFileInfo> webFiles) {
            if (webFiles == null || webFiles.Count <= 0) return;
            files = webFiles;
            totalCount = webFiles.Count;
            foreach (var item in webFiles) {
                totalSize += item.fileSize;
            }
        }

        public void SrartDownload() {
            isDownloading = true;
            for (int i = files.Count - 1; i >= 0; i--) {
                var item = files[i];
                files.RemoveAt(i);
                CreateWebLoader(item);
                if (downloads.Count >= MaxDownloadCount) {
                    return;
                }
            }
        }

        public void Tick() {
            if (!isDownloading) return;
            if (downloads.Count <= 0) return;

            for (int i = downloads.Count - 1; i >= 0; i--) {
                var item = downloads[i];
                item.Tick();
                currentSize += item.CurrentSize;
            }
            SizeChange(currentSize + completeSize);
            currentSize = 0;
        }

        private UnityWebRangeLoader CreateWebLoader(WebFileInfo webFileInfo) {
            XLog.Info($"CreateWebLoader:{webFileInfo.url}");
            //var loader = ReferencePool.Get<UnityWebRangeLoader>();
            var loader = new UnityWebRangeLoader();
            loader.Init(webFileInfo,retryCount);
            downloads.Add(loader);
            loader.OnComplete += OnSingleComplete;
            loader.OnError += OnSingleError;
            loader.StartDownLoad();
            return loader;
        }

        private void OnSingleComplete(UnityWebRangeLoader loader) {
            currentCount++;
            completeSize += loader.CurrentSize;
            onCountProgress?.Invoke(currentCount,totalCount);
            downloads.Remove(loader);
            loader.Release();
            if (currentCount == totalCount) {
                OnAllComplete();
            } else {
                if (files.Count > 0) {
                    CreateWebLoader(files[files.Count - 1]);
                    files.RemoveAt(files.Count - 1);
                }
            }
        }

        private void OnSingleError(UnityWebRangeLoader error) {
            isDownloading = false;
            onError?.Invoke();
        }

        private void OnAllComplete() {
            isDownloading = false;
            onAllComplete?.Invoke();
        }

        private void SizeChange(long cur) {
            //Debug.LogWarning($"SizeChange:{cur},{totalSize}");
            onSizeProgress?.Invoke(cur,totalSize);
        }

        private void Clear() {
            if (downloads.Count > 0) {
                foreach (var item in downloads) {
                    XReferencePool.Return(item);
                }
            }
            downloads.Clear();
            files.Clear();
        }
    }
}