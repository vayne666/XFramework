using System;
using System.Collections.Generic;

namespace XFrame {
    public class UnityWebLoaderGroup : ITick {

        List<WebFileInfo> files;
        private int totalCount; //文件总数
        private int currentCount; //当前已下载数量

        private long totalSize; //文件总大小
        private long completeSize; //已经下载完成的大小
        private long currentSize; //当前已下载大小

        public int MaxDownloadCount = 10; //最大同时下载个数
        public int retryCount = 2; //重试次数
        private bool isDownloading = false;
        List<UnityWebRangeLoader> downloads = new List<UnityWebRangeLoader>();

        public Action<int, int> onCountProgress;
        public Action<ulong, ulong> onSizeProgress;


        public UnityWebLoaderGroup(List<WebFileInfo> webFiles) {
            if (webFiles==null||webFiles.Count<=0) return;
            files = webFiles;
            totalCount = webFiles.Count;
        }

        public void SrartDownload() {
            for (int i = files.Count - 1; i >= 0; i--) {
                var item = files[i];
                files.RemoveAt(i);
                if (downloads.Count >= MaxDownloadCount) {
                    continue;
                }
            }
        }

        public void Tick() {
            if (isDownloading) {

            }
        }






        private UnityWebRangeLoader CreateWebLoader(WebFileInfo webFileInfo) {
            var loader = ObjectPool.Get<UnityWebRangeLoader>();
            loader.Init(webFileInfo, retryCount);
            downloads.Add(loader);
            loader.OnComplete+= OnSingleComplete;
            loader.StartDownLoad();
            return loader;
        }

        private void OnSingleComplete(UnityWebRangeLoader loader) {
            currentCount++;
            onCountProgress?.Invoke(currentCount, totalCount);
            downloads.Remove(loader);
            if (currentCount== totalCount) {
                OnAllComplete();
            } else {
                if (files.Count>0) {
                    CreateWebLoader(files[files.Count]);
                    files.RemoveAt(files.Count);
                }
            }


        }

        private void OnSingleError(UnityWebRangeLoader error) {
            isDownloading = false;

        }

        private void OnAllComplete() {

        }



    }
}
