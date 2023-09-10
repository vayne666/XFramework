namespace XFramework {

    public class WebFileInfo {
        public string url;
        public string savePath;
        public long fileSize;
        public string fileHash;

        public WebFileInfo(string url,long fileSize) {
            this.url = url;
            this.fileSize = fileSize;
            this.savePath = string.Empty;
            this.fileHash = string.Empty;
        }

        public WebFileInfo(string url,string savePath,long fileSize,string fileHash) {
            this.url = url;
            this.savePath = savePath;
            this.fileSize = fileSize;
            this.fileHash = fileHash;
        }
    }
}