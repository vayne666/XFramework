
namespace XFrame {
    public abstract class Manager<T> where T : Manager<T>, ILog, new() {
        private static T _instance;

        public static T Ins {
            get {
                if (_instance == null) {
                    _instance = new T();
                    _instance.Init();
                }

                return _instance;
            }
        }
        public abstract void Init();
        public abstract void UnInit();


    }


    public abstract class TickManager<T> where T : TickManager<T>, ILog, ITick, new() {
        private static T _instance;
        public static T Ins {
            get {
                if (_instance == null) {
                    _instance = new T();
                    _instance.Init();
                }

                return _instance;
            }
        }
        public abstract void Init();
        public abstract void UnInit();
    }







}
