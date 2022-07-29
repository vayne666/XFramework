namespace XFrame {
    public abstract class ResObj {
        public string assetName;
        public abstract bool IsDone { get; }
        public abstract float Progress { get; }

    }

}