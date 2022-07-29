namespace XFrame {
    public enum WebFileStatus {
        None = 0,
        DownLoading,
        DownLoaded,
        Saving,
        Success,
        NetError, //网络错误
        FileMismatchError,
        SaveError, //出错
    }
}