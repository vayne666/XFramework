namespace XFrame {
    public abstract class Singleton<T> where T : Singleton<T>, ILog, new() {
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

        public virtual void UnInit() {
        }
    }
}