namespace XFramework {
    public abstract class AsyncRequest {

        public abstract bool IsDone { get; }
        public abstract float Progress { get; }
    }
}
