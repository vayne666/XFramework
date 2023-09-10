
namespace XFramework {

    public enum SequenceStatus {
        None = 0,
        Success,
        Cancel,
        Error,
    }


    public interface ITask {
        public SequenceStatus SequenceStatus { get; }
        public void Run();
        public void Loop();


    }
}
