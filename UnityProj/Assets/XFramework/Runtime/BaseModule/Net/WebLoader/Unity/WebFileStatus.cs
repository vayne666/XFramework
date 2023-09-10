namespace XFramework {

    public enum WebFileStatus {
        None = 0,
        DownLoading,
        DownLoaded,
        Saving,
        Success,
        NetError, //网络错误
        FileMismatchError,  //文件不匹配（size or md5）
        SaveError, //写文件错误
    }
}